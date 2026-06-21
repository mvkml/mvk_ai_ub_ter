using Newtonsoft.Json;

namespace df_ub_process.Models;

// Cosmos DB document — one document per claim, contains all field payloads
public class UbClaimDocument
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    public string ClaimId { get; set; } = string.Empty;
    public string ProcessedAt { get; set; } = string.Empty;
    public List<ValidationPayload> Fields { get; set; } = new();
}
