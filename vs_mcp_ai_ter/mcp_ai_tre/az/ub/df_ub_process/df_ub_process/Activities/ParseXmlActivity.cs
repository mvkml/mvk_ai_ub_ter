using System.Xml.Linq;
using df_ub_process.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace df_ub_process.Activities;

public static class ParseXmlActivity
{
    [Function("ParseXmlActivity")]
    public static List<RawUbField> ParseXml(
        [ActivityTrigger] string xmlContent,
        FunctionContext context)
    {
        var logger = context.GetLogger("ParseXmlActivity");
        logger.LogInformation("Parsing UB XML ({length} chars)", xmlContent.Length);

        var doc = XDocument.Parse(xmlContent);
        var root = doc.Root ?? throw new InvalidOperationException("XML has no root element.");

        var rawFields = root.Elements()
            .Select(fieldElement => new RawUbField
            {
                FieldName = fieldElement.Name.LocalName,
                Sessions = fieldElement.Elements()
                    .ToDictionary(
                        sessionEl => sessionEl.Name.LocalName,
                        sessionEl => sessionEl.Value.Trim()
                    )
            })
            .ToList();

        logger.LogInformation("Parsed {count} UB fields", rawFields.Count);
        return rawFields;
    }
}
