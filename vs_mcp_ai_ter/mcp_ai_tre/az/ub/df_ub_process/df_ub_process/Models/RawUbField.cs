namespace df_ub_process.Models;

// Output of XML parsing — field name + all session child elements
public class RawUbField
{
    public string FieldName { get; set; } = string.Empty;
    public Dictionary<string, string> Sessions { get; set; } = new();
}
