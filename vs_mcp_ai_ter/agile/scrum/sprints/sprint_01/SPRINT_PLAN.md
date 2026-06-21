# Sprint 01 — MCP-AI-TER
**Sprint Goal:** Working end-to-end pipeline — UB XML upload → Azure Function → Rule-injected JSON → LLM validation result for OCRAdmitDiagCode.
**Sprint Dates:** 2026-06-01 to 2026-06-14
**Status:** Planning

---

## Sprint Stories

| ID | Story | Agent | Status |
|----|-------|-------|--------|
| E01-01 | Azure Blob Storage trigger setup for XML upload | Dev DevOps | ⬜ |
| E01-02 | Azure Function scaffold — Python v4 worker | Dev Azure Function | ⬜ |
| E01-03 | XML parser — extract all field nodes and child session elements | Dev Azure Function | ⬜ |
| E01-04 | Session resolver — identify latest non-empty session per field | Dev Azure Function | ⬜ |
| E01-05 | Previous values collector — preserve session history array | Dev Azure Function | ⬜ |
| E01-06 | JSON payload builder — assemble field data into validation payload | Dev Azure Function | ⬜ |
| E02-01 | TransformationEngineRules table — schema + migration | Dev SQL | ⬜ |
| E02-04 | Seed data — 4 core UB fields with rule metadata | Dev SQL | ⬜ |
| E02-05 | Rule lookup query — get_rule_by_field_id(fieldId) | Dev SQL | ⬜ |
| E02-06 | Rule injection into JSON payload — attach ruleId, mapId, ruleDescription | Dev Azure Function | ⬜ |
| E03-01 | LLM client setup — Azure OpenAI GPT-4o connection | Dev AI | ⬜ |
| E03-03 | System prompt — bounded validation, evidence-grounded, no hallucination | Dev AI | ⬜ |
| E03-04 | Validation prompt template — inject fieldValue + ruleDescription | Dev AI | ⬜ |
| E03-05 | LLM validation call — OCRAdmitDiagCode validation with structured response | Dev AI | ⬜ |
| E03-06 | Confidence scoring — parse confidenceScore from LLM response | Dev AI | ⬜ |

---

## Sprint Execution Order

```
Step 1 — DB (Dev SQL)
  E02-01  TransformationEngineRules table created
  E02-04  Seed data: OCRAdmitDiagCode, OCRMemberID, OCRRevenueCode, OCRNonCoveredCharges
  E02-05  Rule lookup query working

Step 2 — Azure Function (Dev Azure Function)
  E01-02  Azure Function scaffold
  E01-03  XML parser
  E01-04  Session resolver
  E01-05  Previous values collector
  E01-06  JSON payload builder
  E02-06  Rule injection (calls DB rule lookup)

Step 3 — AI Engine (Dev AI)
  E03-01  LLM client setup
  E03-03  System prompt
  E03-04  Validation prompt template
  E03-05  LLM validation call
  E03-06  Confidence score parsing

Step 4 — DevOps (Dev DevOps)
  E01-01  Azure Blob trigger setup — connect upload to Azure Function
```

---

## Sprint Acceptance Criteria

1. Upload `sample_ub_claim.xml` to Azure Blob Storage
2. Azure Function triggers automatically
3. OCRAdmitDiagCode field extracted with latest session value
4. JSON payload built with ruleId 5001, mapId 7001 injected
5. LLM validates field value against rule description
6. Response returned:
```json
{
  "fieldName": "OCRAdmitDiagCode",
  "isValidated": true,
  "validationReason": "<LLM explanation>",
  "confidenceScore": 0.94,
  "humanReviewRequired": false
}
```

---

## Sample XML for Sprint 01 Testing

```xml
<UBClaim>
  <OCRAdmitDiagCode>
    <OCRPlug>A100</OCRPlug>
    <ProcessOCRData>A101</ProcessOCRData>
    <FinalEdit>A123</FinalEdit>
    <Corrects>A124</Corrects>
  </OCRAdmitDiagCode>
  <OCRMemberID>
    <OCRPlug>ABC123</OCRPlug>
    <FinalEdit>ABX-123</FinalEdit>
  </OCRMemberID>
  <OCRRevenueCode>
    <OCRPlug>0450</OCRPlug>
  </OCRRevenueCode>
  <OCRNonCoveredCharges>
    <FinalEdit>50000</FinalEdit>
  </OCRNonCoveredCharges>
</UBClaim>
```

---

## Sprint Team

| Agent | Sprint Responsibility |
|-------|----------------------|
| Scrum Master | Track sprint progress, enforce worklogs |
| Product Owner | Clarify acceptance criteria |
| Architect | JSON payload contract, LLM prompt design review |
| Dev SQL | E02 — Rule DB tables and seed data |
| Dev Azure Function | E01 — XML parsing + JSON transformation + rule injection |
| Dev AI | E03 — LLM client, prompt, validation call |
| Dev DevOps | E01-01 — Azure Blob trigger setup |
