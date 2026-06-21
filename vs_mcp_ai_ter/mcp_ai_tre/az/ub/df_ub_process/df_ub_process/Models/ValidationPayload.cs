namespace df_ub_process.Models;

// Full field payload — UB field data + injected rule metadata + AI validation result (null until LLM fills it)
public class ValidationPayload
{
    public int? FieldId { get; set; }
    public string FieldName { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string FieldValue { get; set; } = string.Empty;
    public string LatestSession { get; set; } = string.Empty;
    public List<SessionEntry> PreviousValues { get; set; } = new();
    public int? RuleId { get; set; }
    public int? MapId { get; set; }
    public int? ExecutionOrder { get; set; }
    public string? RuleDescription { get; set; }
    public bool? IsValidated { get; set; }
    public string? ValidationReason { get; set; }
    public double? ConfidenceScore { get; set; }
}
