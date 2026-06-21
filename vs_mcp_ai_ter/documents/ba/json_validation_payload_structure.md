# json_validation_payload_structure.md

# JSON Validation Payload Structure

## Standardized AI Validation Input and Output Design

---

# 1. Overview

The JSON validation payload is the standardized data structure passed from the XML extraction layer to the AI validation engine.

The purpose of this JSON structure is to convert complex MCP XML session data into a clean, consistent, and AI-friendly format.

---

# 2. Purpose

The JSON payload helps to:

* simplify XML data
* identify latest field values
* attach rule IDs and map IDs
* provide rule context to the LLM
* capture validation results
* support audit and review

---

# 3. Why JSON Is Required

Direct XML processing by the LLM is not recommended because:

* XML may be large
* session structures may be complex
* latest values may be difficult to identify
* unnecessary tokens may increase cost
* validation consistency may reduce

Instead:

```text
XML → Azure Function → JSON → LLM Validation
```

---

# 4. High-Level Payload Flow

```text
UB XML File
↓
Azure Function
↓
Extract Latest Field Values
↓
Attach RuleId / MapId
↓
Generate JSON Payload
↓
Send to LLM
↓
Receive Validation Result
```

---

# 5. Basic Field-Level JSON Structure

```json
{
  "fieldName": "OCRAdmitDiagCode",
  "fieldValue": "A123",
  "latestSession": "FinalEdit",
  "ruleId": 5001,
  "mapId": 7001
}
```

---

# 6. Recommended Full Field Structure

```json
{
  "fieldId": 101,
  "fieldName": "OCRAdmitDiagCode",
  "displayName": "Admit Diagnosis Code",
  "fieldValue": "A123",
  "latestSession": "FinalEdit",
  "previousValues": [
    {
      "session": "OCRPlug",
      "value": "A100"
    },
    {
      "session": "ProcessOCRData",
      "value": "A101"
    }
  ],
  "ruleId": 5001,
  "mapId": 7001,
  "executionOrder": 1,
  "ruleDescription": "Admit diagnosis code must follow valid diagnosis code format.",
  "isValidated": null,
  "validationReason": null,
  "confidenceScore": null
}
```

---

# 7. Claim-Level JSON Structure

```json
{
  "claimId": "UB123456",
  "claimType": "UB",
  "documentType": "Medical",
  "workflowTask": "FinalEdit",
  "sourceSystem": "MCP",
  "fields": [
    {
      "fieldName": "OCRAdmitDiagCode",
      "fieldValue": "A123",
      "ruleId": 5001,
      "mapId": 7001
    },
    {
      "fieldName": "OCRNonCoveredCharges",
      "fieldValue": "50000",
      "ruleId": 5002,
      "mapId": 7002
    }
  ]
}
```

---

# 8. Rule Metadata in JSON

Each field should carry enough rule metadata for AI validation.

Recommended metadata:

* ruleId
* mapId
* fieldId
* executionOrder
* ruleDescription
* validationType
* expectedFormat
* severity

Example:

```json
{
  "ruleId": 5001,
  "mapId": 7001,
  "validationType": "FORMAT",
  "severity": "HIGH",
  "ruleDescription": "Value must be a valid diagnosis code format."
}
```

---

# 9. Validation Output Structure

After LLM validation, the response should update validation details.

```json
{
  "fieldName": "OCRAdmitDiagCode",
  "fieldValue": "A123",
  "isValidated": false,
  "validationReason": "The value does not match the expected diagnosis code format.",
  "confidenceScore": 0.94,
  "recommendedAction": "Send to Final Edit review"
}
```

---

# 10. Full Validation Response Example

```json
{
  "claimId": "UB123456",
  "validationStatus": "FAILED",
  "validatedBy": "LLM",
  "modelName": "gpt-4o-mini",
  "fields": [
    {
      "fieldName": "OCRAdmitDiagCode",
      "fieldValue": "A123",
      "isValidated": false,
      "validationReason": "Invalid diagnosis code format.",
      "confidenceScore": 0.94,
      "recommendedAction": "Human review required"
    },
    {
      "fieldName": "OCRMemberID",
      "fieldValue": "ABC123",
      "isValidated": true,
      "validationReason": "Member ID satisfies the validation rule.",
      "confidenceScore": 0.98,
      "recommendedAction": "No action required"
    }
  ]
}
```

---

# 11. Validation Status Values

Recommended status values:

| Status          | Meaning                    |
| --------------- | -------------------------- |
| PASSED          | Field validation passed    |
| FAILED          | Field validation failed    |
| WARNING         | Possible issue detected    |
| REVIEW_REQUIRED | Human review needed        |
| NOT_APPLICABLE  | Rule not applicable        |
| ERROR           | System or processing error |

---

# 12. Confidence Score

The confidence score helps decide whether human review is required.

Example logic:

| Confidence Score | Action                |
| ---------------- | --------------------- |
| >= 0.90          | Auto accept           |
| 0.70 - 0.89      | Review optional       |
| < 0.70           | Human review required |

---

# 13. Recommended Human Review Flag

```json
{
  "humanReviewRequired": true,
  "reviewReason": "Low confidence or failed validation"
}
```

This supports human-in-the-loop architecture.

---

# 14. Error Handling Structure

Example:

```json
{
  "fieldName": "OCRMemberID",
  "errorCode": "MISSING_VALUE",
  "errorMessage": "Latest session value not found",
  "isValidated": false
}
```

---

# 15. Audit Fields

For enterprise systems, include audit fields.

```json
{
  "createdDate": "2026-06-01T10:30:00Z",
  "validatedDate": "2026-06-01T10:30:10Z",
  "validatedBy": "AI_VALIDATION_ENGINE",
  "correlationId": "corr-12345"
}
```

---

# 16. Why This Payload Is Important

This JSON structure becomes the contract between:

* Azure Function
* rule lookup service
* LLM validation engine
* validation dashboard
* audit logging system

A stable JSON contract makes the system:

* scalable
* testable
* reusable
* easier to maintain

---

# 17. Summary

The JSON validation payload is the foundation of the MCP-AI-TER validation architecture.

It converts complex XML workflow data into structured AI-ready input.

The payload supports:

* latest field value extraction
* rule metadata mapping
* LLM validation
* confidence scoring
* human review
* audit logging
