# xml_session_based_structure.md

# XML Session-Based Structure

## MCP XML Workflow Architecture

---

# 1. Overview

The MCP workflow uses an XML-based session architecture to store and track healthcare claim field values throughout workflow processing.

Each workflow task acts as an independent session that can:

* update field values
* modify OCR results
* correct validation errors
* maintain workflow history

The XML session architecture enables:

* task-level tracking
* audit history
* correction visibility
* workflow progression monitoring

---

# 2. Purpose of XML Session Structure

The XML structure is designed to:

* store OCR extracted values
* preserve workflow history
* support multiple task updates
* allow correction tracking
* maintain latest field values

This architecture ensures:

* no data loss between tasks
* historical visibility
* workflow traceability

---

# 3. Workflow Session Concept

Each MCP workflow task represents a separate session.

Example workflow tasks:

* OCR Plug
* Process OCR Data
* Final Edit
* Corrects
* Critical Review

Each task may:

* update the same field
* create new values
* correct previous values

---

# 4. Example XML Structure

Example:

```xml id="96pg8o"
<OCRAdmitDiagCode>
    <OCRPlug>A100</OCRPlug>
    <ProcessOCRData>A101</ProcessOCRData>
    <FinalEdit>A123</FinalEdit>
    <Corrects>A124</Corrects>
</OCRAdmitDiagCode>
```

In this example:

* OCRPlug extracted initial value
* ProcessOCRData normalized value
* FinalEdit corrected value
* Corrects updated final corrected value

---

# 5. Latest Session Value Concept

The latest workflow session value becomes the active field value.

Example:

| Session        | Value |
| -------------- | ----- |
| OCRPlug        | A100  |
| ProcessOCRData | A101  |
| FinalEdit      | A123  |
| Corrects       | A124  |

Active value:

```text id="w4ybzf"
A124
```

This mechanism allows:

* latest correction tracking
* final validation consistency
* workflow audit history

---

# 6. Why Multiple Sessions Are Required

A single field may require multiple updates because:

* OCR may extract incorrect values
* users may manually correct values
* business validation may fail
* downstream tasks may require adjustments

The session structure preserves:

* original OCR value
* corrected values
* workflow changes

---

# 7. Common UB Fields in XML

Example UB fields:

| Field Name           | Purpose               |
| -------------------- | --------------------- |
| OCRAdmitDiagCode     | Admission diagnosis   |
| OCRMemberID          | Insurance member ID   |
| OCRRevenueCode       | Revenue code          |
| OCRNonCoveredCharges | Non-covered charges   |
| OCRPatientName       | Patient details       |
| OCRInsurancePlan     | Insurance information |

Each field may contain:

* multiple task sessions
* correction history
* validation updates

---

# 8. Current Workflow Behavior

Current processing flow:

```text id="y3pspn"
OCR Extraction
↓
XML Session Creation
↓
Task Updates
↓
Final Edit Corrections
↓
Critical Review Updates
↓
Final Workflow Output
```

---

# 9. Session Update Lifecycle

## Step 1 — OCR Extraction

OCR extracts initial values.

Example:

```xml id="9tm8pa"
<OCRMemberID>
    <OCRPlug>ABC123</OCRPlug>
</OCRMemberID>
```

---

## Step 2 — Processing Task

Normalization or formatting updates occur.

```xml id="6v72r4"
<OCRMemberID>
    <OCRPlug>ABC123</OCRPlug>
    <ProcessOCRData>ABC-123</ProcessOCRData>
</OCRMemberID>
```

---

## Step 3 — Final Edit

Human correction occurs.

```xml id="7s0xl4"
<OCRMemberID>
    <OCRPlug>ABC123</OCRPlug>
    <ProcessOCRData>ABC-123</ProcessOCRData>
    <FinalEdit>ABX-123</FinalEdit>
</OCRMemberID>
```

---

# 10. Advantages of XML Session Structure

| Advantage             | Description                  |
| --------------------- | ---------------------------- |
| Auditability          | Preserve workflow history    |
| Correction Tracking   | View updated values          |
| Traceability          | Track task-level changes     |
| Rollback Visibility   | Understand previous values   |
| Workflow Transparency | Monitor validation lifecycle |

---

# 11. Current Technical Challenges

## Challenge 1 — Large XML Complexity

Large healthcare claims contain:

* hundreds of fields
* multiple sessions per field
* deeply nested structures

---

## Challenge 2 — Manual Validation Dependency

Users manually:

* review latest values
* compare sessions
* validate corrections

---

## Challenge 3 — Rule Maintenance Complexity

Transformation engine rules must:

* identify latest values
* apply correct validations
* support task-specific logic

---

## Challenge 4 — QA Overhead

QA must validate:

* session updates
* latest value selection
* correction flows
* edge cases

---

# 12. AI Opportunity in XML Processing

AI-assisted systems can improve:

* latest session identification
* dynamic validation
* intelligent correction suggestions
* anomaly detection
* field consistency validation

---

# 13. Proposed AI-Based XML Processing

Future AI workflow:

```text id="y6qf7z"
XML Upload
↓
Azure Function
↓
Session Extraction
↓
Latest Value Detection
↓
JSON Transformation
↓
LLM Validation
```

---

# 14. Proposed JSON Structure

Example transformed JSON:

```json
{
  "fieldName": "OCRAdmitDiagCode",
  "latestValue": "A124",
  "previousValues": [
    "A100",
    "A101",
    "A123"
  ],
  "latestSession": "Corrects",
  "ruleId": 101,
  "mapId": 501
}
```

---

# 15. Benefits of AI-Based Session Processing

| Current System        | AI-Based System                  |
| --------------------- | -------------------------------- |
| Manual session review | Automated latest value reasoning |
| Hardcoded validation  | Dynamic validation               |
| Static workflows      | Intelligent processing           |
| High QA effort        | Reduced maintenance              |

---

# 16. Human-in-the-Loop Opportunity

AI can:

* recommend corrections
* identify anomalies
* validate latest values

Humans can:

* approve exceptions
* handle disputes
* review low-confidence scenarios

---

# 17. Summary

The MCP XML session architecture provides:

* workflow tracking
* correction history
* task-level updates
* audit visibility

However, the current architecture introduces:

* large XML complexity
* manual validation overhead
* hardcoded logic dependency
* significant QA maintenance

These limitations create opportunities for:

* AI-assisted XML reasoning
* dynamic validation systems
* intelligent workflow automation
