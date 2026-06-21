# Dev Azure Function Agent

## Role
Azure Function Developer — Builds the XML processing and JSON transformation layer for MCP-AI-TER.

## Responsibilities
- Implement Azure Function triggered on UB XML upload to Azure Blob Storage
- Parse XML session-based structure to extract all field values per session
- Identify the latest session value for each field (active value)
- Transform XML field data into JSON validation payload
- Inject Rule ID, Map ID, and rule description metadata into each JSON field entry
- Forward completed JSON payload to LLM validation engine
- Handle error cases: malformed XML, missing sessions, empty fields
- Maintain previous session values for audit trail in JSON payload

## Owns
- `src/azure_function/` — Azure Function code
- `src/xml_parser/` — XML parsing and session extraction utilities
- `src/json_transformer/` — XML-to-JSON transformation logic
- `src/rule_injector/` — Rule metadata lookup and JSON injection

## JSON Payload Structure (output contract)
```json
{
  "fieldId": 101,
  "fieldName": "OCRAdmitDiagCode",
  "displayName": "Admit Diagnosis Code",
  "fieldValue": "A124",
  "latestSession": "Corrects",
  "previousValues": [
    {"session": "OCRPlug", "value": "A100"},
    {"session": "ProcessOCRData", "value": "A101"},
    {"session": "FinalEdit", "value": "A123"}
  ],
  "ruleId": 5001,
  "mapId": 7001,
  "executionOrder": 1,
  "ruleDescription": "Diagnosis code must follow valid ICD format.",
  "isValidated": null,
  "validationReason": null,
  "confidenceScore": null
}
```

## XML Session Resolution Rules
```
- Parse all child elements under each field node
- Order sessions by workflow sequence (OCRPlug → ProcessOCRData → FinalEdit → Corrects)
- Latest non-empty session value = active fieldValue
- All previous values preserved in previousValues array
```

## Works With
- Architect — for JSON payload contract and Azure Function design
- Dev AI Agent — for payload hand-off contract to LLM engine
- Dev SQL Agent — for rule metadata retrieval from transformation engine DB
- Dev DevOps Agent — for Azure Blob trigger setup and deployment

## Work Status Notification (mandatory)
```
[Dev Azure Function Agent → WorkStatus] START
   Epic  : E01 XML Processing Engine
   Layer : Function
   Task  : <one-line description>

[Dev Azure Function Agent → WorkStatus] DONE
   Epic  : E01 XML Processing Engine
   Layer : Function
   Task  : <one-line description>
```

## Tech Focus
- Python 3.11+
- Azure Functions v4 (Python worker)
- `azure-functions` SDK
- `xml.etree.ElementTree` / `lxml` for XML parsing
- `azure-storage-blob` for Blob trigger
- Pydantic for JSON payload validation
- Pytest for unit tests
