using df_ub_process.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask;
using Microsoft.Extensions.Logging;

namespace df_ub_process.Orchestrators;

public static class UbClaimOrchestrator
{
    [Function("UbClaimOrchestrator")]
    public static async Task<UbClaimDocument> RunAsync(
        [OrchestrationTrigger] TaskOrchestrationContext context)
    {
        var logger = context.CreateReplaySafeLogger("UbClaimOrchestrator");
        var input = context.GetInput<OrchestratorInput>()!;

        logger.LogInformation("Orchestration started for claim: {claimId}", input.ClaimId);

        // Step 1 — Parse XML into raw field list
        var rawFields = await context.CallActivityAsync<List<RawUbField>>(
            "ParseXmlActivity", input.XmlContent);

        // Step 2 — Resolve latest session per field (parallel fan-out)
        var resolveTasks = rawFields
            .Select(f => context.CallActivityAsync<UbField>("ResolveSessionsActivity", f))
            .ToList();
        var ubFields = await Task.WhenAll(resolveTasks);

        // Step 3 — Inject rule metadata from TransformationEngineRules DB (parallel fan-out)
        var injectTasks = ubFields
            .Select(f => context.CallActivityAsync<ValidationPayload>("InjectRulesActivity", f))
            .ToList();
        var payloads = await Task.WhenAll(injectTasks);

        // Step 4 — Assemble Cosmos DB document (sorted by executionOrder)
        var document = new UbClaimDocument
        {
            Id = $"{input.ClaimId}_{context.InstanceId}",
            ClaimId = input.ClaimId,
            ProcessedAt = context.CurrentUtcDateTime.ToString("o"),
            Fields = [.. payloads.OrderBy(p => p.ExecutionOrder ?? int.MaxValue)]
        };

        await context.CallActivityAsync("SaveCosmosActivity", document);

        logger.LogInformation(
            "Orchestration complete for claim: {claimId} — {count} fields processed",
            input.ClaimId, document.Fields.Count);

        return document;
    }
}
