using df_ub_process.Models;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace df_ub_process.Activities;

public static class SaveCosmosActivity
{
    // Static singleton — CosmosClient is thread-safe and should be reused across invocations
    private static readonly Lazy<CosmosClient> _client = new(() =>
        new CosmosClient(Environment.GetEnvironmentVariable("CosmosDbConnectionString")!));

    [Function("SaveCosmosActivity")]
    public static async Task SaveAsync(
        [ActivityTrigger] UbClaimDocument document,
        FunctionContext context)
    {
        var logger = context.GetLogger("SaveCosmosActivity");

        var dbName = Environment.GetEnvironmentVariable("CosmosDbName")!;
        var containerName = Environment.GetEnvironmentVariable("CosmosContainerName")!;

        var container = _client.Value.GetContainer(dbName, containerName);
        var response = await container.UpsertItemAsync(document, new PartitionKey(document.ClaimId));

        logger.LogInformation(
            "Saved claim {claimId} to Cosmos DB (id={id}, RU={charge})",
            document.ClaimId, document.Id, response.RequestCharge);
    }
}
