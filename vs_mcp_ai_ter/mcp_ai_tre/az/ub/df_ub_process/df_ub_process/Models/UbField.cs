namespace df_ub_process.Models;

// After session resolution — latest session value identified
public class UbField
{
    public string FieldName { get; set; } = string.Empty;
    public string FieldValue { get; set; } = string.Empty;
    public string LatestSession { get; set; } = string.Empty;
    public List<SessionEntry> PreviousValues { get; set; } = new();
}
