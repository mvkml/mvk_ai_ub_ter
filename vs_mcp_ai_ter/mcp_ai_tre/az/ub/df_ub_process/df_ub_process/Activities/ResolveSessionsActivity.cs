using df_ub_process.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace df_ub_process.Activities;

public static class ResolveSessionsActivity
{
    // Sessions in processing priority order — latest non-empty session wins
    private static readonly string[] SessionOrder =
        ["OCRPlug", "ProcessOCRData", "FinalEdit", "Corrects"];

    [Function("ResolveSessionsActivity")]
    public static UbField ResolveSession(
        [ActivityTrigger] RawUbField rawField,
        FunctionContext context)
    {
        var logger = context.GetLogger("ResolveSessionsActivity");

        string? latestSession = null;
        string? fieldValue = null;
        var previousValues = new List<SessionEntry>();

        foreach (var sessionName in SessionOrder)
        {
            if (rawField.Sessions.TryGetValue(sessionName, out var value) &&
                !string.IsNullOrWhiteSpace(value))
            {
                // Push current latest into previous history before replacing it
                if (latestSession is not null)
                    previousValues.Add(new SessionEntry { Session = latestSession, Value = fieldValue! });

                latestSession = sessionName;
                fieldValue = value;
            }
        }

        logger.LogInformation(
            "Field {field}: latestSession={session}, value={value}",
            rawField.FieldName, latestSession, fieldValue);

        return new UbField
        {
            FieldName = rawField.FieldName,
            FieldValue = fieldValue ?? string.Empty,
            LatestSession = latestSession ?? "Unknown",
            PreviousValues = previousValues
        };
    }
}
