namespace df_ub_process.Models;

// Rule record from TransformationEngineRules SQL table
public class RuleMetadata
{
    public int FieldId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public int RuleId { get; set; }
    public int MapId { get; set; }
    public int ExecutionOrder { get; set; }
    public string RuleDescription { get; set; } = string.Empty;
}
