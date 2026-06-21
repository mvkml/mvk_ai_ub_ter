using df_ub_process.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;

namespace df_ub_process.Triggers;

public static class BlobUploadTrigger
{
    /// <summary>
    /// Fires when a UB XML file is uploaded to the 'ub-claims' blob container.
    /// Starts a UbClaimOrchestrator durable orchestration for that claim.
    /// </summary>
    [Function("BlobUploadTrigger")]
    public static async Task RunAsync(
        [BlobTrigger("ub-claims/{name}", Connection = "AzureWebJobsStorage")] string xmlContent,
        string name,
        [DurableClient] DurableTaskClient client,
        FunctionContext context)
    {
        var logger = context.GetLogger("BlobUploadTrigger");

        var claimId = Path.GetFileNameWithoutExtension(name);
        logger.LogInformation("UB XML uploaded: blob={name}, claimId={claimId}", name, claimId);

        var input = new OrchestratorInput
        {
            ClaimId = claimId,
            XmlContent = xmlContent
        };

        var instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
            "UbClaimOrchestrator", input);

        logger.LogInformation(
            "Started UbClaimOrchestrator for claimId={claimId}, instanceId={instanceId}",
            claimId, instanceId);
    }
}
