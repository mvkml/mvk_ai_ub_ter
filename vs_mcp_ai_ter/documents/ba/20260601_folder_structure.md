# MCP-AI-TER — Project Folder Structure
**Logged:** 2026-06-01
**Status:** Proposed — Sprint 01

---

## Architecture Summary

| Component | Folder | Technology | Responsibility |
|-----------|--------|------------|----------------|
| UB XML Pipeline | `af_ub_durable/` | Azure Durable Functions (Python) | Blob trigger → parse XML → extract UB fields → save JSON to Cosmos DB |
| MCP Tool Server | `api_mcp_ter/` | FastAPI + FastMCP | Expose rule lookup tools for LLM to call at runtime |
| SQL Schema | `sql/` | SQL Server / Azure SQL | Transformation engine rules + validation logs |
| Dashboard | `dashboard/` | React.js / Streamlit | Validation results, HITL review, monitoring |
| Infrastructure | `infrastructure/` | Azure Bicep | IaC — provision all Azure resources |

---

## Full Folder Structure

```
vs_mcp_ai_ter/
│
├── agile/                                  # Agile team artifacts (already in place)
│   ├── team/
│   ├── product_owner/
│   ├── scrum/
│   └── worklogs/
│
├── documents/
│   └── ba/
│       ├── 20260601_folder_structure.md    ← THIS FILE
│       └── (other BA docs)
│
├── af_ub_durable/                          # Azure Durable Functions — UB XML Pipeline
│   ├── function_app.py                     # Entry point — registers all functions
│   ├── host.json                           # Azure Function host config
│   ├── local.settings.json                 # Local dev settings (not committed)
│   ├── requirements.txt
│   │
│   ├── orchestrators/
│   │   └── ub_claim_orchestrator.py        # Durable orchestrator — sequences all activities
│   │
│   ├── activities/
│   │   ├── parse_xml.py                    # Activity: parse UB XML → raw field nodes
│   │   ├── extract_fields.py               # Activity: extract OCR field names + sessions
│   │   ├── resolve_sessions.py             # Activity: pick latest non-empty session per field
│   │   ├── build_payload.py                # Activity: assemble JSON validation payload
│   │   ├── inject_rules.py                 # Activity: attach ruleId, mapId, ruleDescription
│   │   └── save_cosmos.py                  # Activity: write final JSON to Cosmos DB
│   │
│   ├── triggers/
│   │   └── blob_trigger.py                 # HTTP / Blob trigger — starts orchestrator
│   │
│   ├── models/
│   │   ├── ub_field.py                     # Pydantic model: UBField (fieldId, fieldName, sessions)
│   │   ├── validation_payload.py           # Pydantic model: ValidationPayload (full JSON contract)
│   │   └── rule_metadata.py                # Pydantic model: RuleMetadata (ruleId, mapId, ruleDescription)
│   │
│   ├── db/
│   │   └── rule_repository.py              # DB access: get_rule_by_field_id(fieldId)
│   │
│   └── tests/
│       ├── test_parse_xml.py
│       ├── test_resolve_sessions.py
│       ├── test_build_payload.py
│       └── test_inject_rules.py
│
├── api_mcp_ter/                            # FastAPI MCP Tool Server — rule tools for LLM
│   ├── main.py                             # FastAPI app entry point
│   ├── requirements.txt
│   ├── .env.example
│   │
│   ├── mcp_server/
│   │   ├── server.py                       # FastMCP server — registers all tools
│   │   ├── tools/
│   │   │   ├── get_rule_description.py     # Tool: get_rule_description(ruleId, mapId)
│   │   │   ├── get_field_rules.py          # Tool: get_field_rules(fieldId)
│   │   │   └── get_related_fields.py       # Tool: get_related_fields(fieldId)
│   │   └── schemas/
│   │       ├── rule_schema.py              # Pydantic: RuleDescriptionResponse
│   │       └── field_schema.py             # Pydantic: FieldRulesResponse
│   │
│   ├── routers/
│   │   └── rules.py                        # FastAPI router: /rules/* REST endpoints
│   │
│   ├── db/
│   │   ├── connection.py                   # SQLAlchemy connection + session factory
│   │   └── rule_repository.py              # Rule DB queries
│   │
│   └── tests/
│       ├── test_get_rule_description.py
│       └── test_get_field_rules.py
│
├── sql/                                    # SQL schema + migrations
│   ├── migrations/
│   │   ├── 001_create_transformation_engine_rules.sql
│   │   ├── 002_create_validation_logs.sql
│   │   └── 003_create_human_override_logs.sql
│   └── seed/
│       └── seed_ub_fields.sql              # Seed: OCRAdmitDiagCode, OCRMemberID, OCRRevenueCode, OCRNonCoveredCharges
│
├── dashboard/                              # Validation Dashboard (Phase 3)
│   └── (React.js or Streamlit — Sprint 5+)
│
└── infrastructure/                         # Azure Bicep / IaC (Phase 1 DevOps)
    ├── main.bicep
    ├── storage.bicep
    ├── function_app.bicep
    ├── cosmos_db.bicep
    ├── sql_server.bicep
    ├── openai.bicep
    └── key_vault.bicep
```

---

## Data Flow (Sprint 01 Target)

```
[Azure Blob Storage]
    ↓ (XML uploaded)
[blob_trigger.py]
    ↓ (starts orchestrator)
[ub_claim_orchestrator.py]           ← Durable Orchestrator
    ↓
    ├── parse_xml.py                  ← Activity 1: XML → raw fields
    ├── extract_fields.py             ← Activity 2: field nodes + sessions
    ├── resolve_sessions.py           ← Activity 3: latest session per field
    ├── build_payload.py              ← Activity 4: JSON payload
    ├── inject_rules.py               ← Activity 5: rule metadata from DB
    └── save_cosmos.py                ← Activity 6: write to Cosmos DB
         ↓
[Cosmos DB — JSON stored]
         ↓
[api_mcp_ter — FastAPI MCP tools]    ← LLM calls tools at runtime
         ↓
[Azure OpenAI GPT-4o]                ← LLM validates field against rules
         ↓
[Validation Result JSON]
```

---

## Cosmos DB Document Structure (target output)

```json
{
  "id": "claim_20260601_001",
  "claimId": "UB2026001",
  "processedAt": "2026-06-01T10:00:00Z",
  "fields": [
    {
      "fieldId": 101,
      "fieldName": "OCRAdmitDiagCode",
      "displayName": "Admit Diagnosis Code",
      "fieldValue": "A124",
      "latestSession": "Corrects",
      "previousValues": [
        { "session": "OCRPlug", "value": "A100" },
        { "session": "ProcessOCRData", "value": "A101" },
        { "session": "FinalEdit", "value": "A123" }
      ],
      "ruleId": 5001,
      "mapId": 7001,
      "ruleDescription": "Diagnosis code must follow valid ICD-10 format.",
      "isValidated": null,
      "validationReason": null,
      "confidenceScore": null
    }
  ]
}
```

---

## Naming Convention Summary

| Folder | Pattern | Rationale |
|--------|---------|-----------|
| `af_ub_durable` | `af_` = Azure Function, `ub_` = UB claim, `durable` = Durable Functions | Technology-first naming |
| `api_mcp_ter` | `api_` = API server, `mcp_` = MCP tools, `ter` = TER (Transformation Engine Rules) | Maps to MCP-AI-TER project identity |
| `sql/` | Flat, standard | SQL is infrastructure, not a service |
| `dashboard/` | Flat, standard | UI layer, single component |
| `infrastructure/` | Flat, standard | IaC layer |
