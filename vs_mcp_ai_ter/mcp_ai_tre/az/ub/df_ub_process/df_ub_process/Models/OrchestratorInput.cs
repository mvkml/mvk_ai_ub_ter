namespace df_ub_process.Models;

// Passed from blob trigger to the durable orchestrator
public class OrchestratorInput
{
    public string ClaimId { get; set; } = string.Empty;
    public string XmlContent { get; set; } = string.Empty;
}
