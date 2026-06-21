using df_ub_process.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace df_ub_process.Activities;

public static class InjectRulesActivity
{
    private const string SqlQuery = @"
        SELECT TOP 1 FieldId, DisplayName, RuleId, MapId, ExecutionOrder, RuleDescription
        FROM TransformationEngineRules
        WHERE FieldName = @FieldName AND IsActive = 1
        ORDER BY ExecutionOrder";

    [Function("InjectRulesActivity")]
    public static async Task<ValidationPayload> InjectRules(
        [ActivityTrigger] UbField ubField,
        FunctionContext context)
    {
        var logger = context.GetLogger("InjectRulesActivity");

        var payload = new ValidationPayload
        {
            FieldName = ubField.FieldName,
            FieldValue = ubField.FieldValue,
            LatestSession = ubField.LatestSession,
            PreviousValues = ubField.PreviousValues
        };

        try
        {
            var connectionString = Environment.GetEnvironmentVariable("SqlConnectionString")!;
            using var conn = new SqlConnection(connectionString);
            using var cmd = new SqlCommand(SqlQuery, conn);
            cmd.Parameters.AddWithValue("@FieldName", ubField.FieldName);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                payload.FieldId = reader.GetInt32(0);
                payload.DisplayName = reader.GetString(1);
                payload.RuleId = reader.GetInt32(2);
                payload.MapId = reader.GetInt32(3);
                payload.ExecutionOrder = reader.GetInt32(4);
                payload.RuleDescription = reader.GetString(5);

                logger.LogInformation(
                    "Rule injected for {field}: ruleId={ruleId}, mapId={mapId}",
                    ubField.FieldName, payload.RuleId, payload.MapId);
            }
            else
            {
                logger.LogWarning("No rule found for field: {field} — payload has no rule metadata", ubField.FieldName);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Rule lookup failed for {field} — proceeding without rule metadata", ubField.FieldName);
        }

        return payload;
    }
}
