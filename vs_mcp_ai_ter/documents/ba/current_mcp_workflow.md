# current_mcp_workflow.md

# MCP Current Workflow Understanding

## UB Form Processing Workflow in MCP

---

# 1. Overview

The MCP (Master Control Program) workflow is responsible for processing healthcare claim forms such as:

* UB Forms
* HCFA Forms
* Medical claim documents

The workflow consists of multiple processing stages where:

* OCR extracts document data
* tasks validate and correct fields
* users review and update values
* final claim information is prepared for downstream systems

The MCP workflow is session-driven and XML-based.

---

# 2. Current MCP Workflow Stages

The UB workflow contains multiple workflow tasks.

Example workflow stages:

| Workflow Task    | Purpose                         |
| ---------------- | ------------------------------- |
| Entry            | Initial document intake         |
| OCR Plug         | OCR extraction process          |
| Process OCR Data | OCR normalization               |
| Extract OCR Data | Structured field extraction     |
| IC Prep          | Initial claim preparation       |
| IC Update        | Claim updates                   |
| Final Edit       | Human validation and correction |
| Corrects         | Error correction                |
| Critical Review  | Final business review           |
| Fax Check        | Fax validation                  |
| Merge TIFF       | Image merge processing          |
| QI Verify        | Quality verification            |

---

# 3. Workflow Architecture

The MCP workflow follows a sequential task-processing architecture.

```text
Document Intake
↓
OCR Extraction
↓
Field Extraction
↓
Validation
↓
Correction
↓
Critical Review
↓
Quality Verification
↓
Final Processing
```

Each workflow task updates the document XML session data.

---

# 4. XML-Based Session Structure

The MCP workflow stores document field values in XML format.

Each task updates field values independently.

Example:

```xml
<OCRAdmitDiagCode>
    <EntrySession>A100</EntrySession>
    <FinalEditSession>A123</FinalEditSession>
    <CorrectsSession>A124</CorrectsSession>
</OCRAdmitDiagCode>
```

The latest session value is considered the active field value.

---

# 5. Session-Based Processing

Every workflow task acts as an independent session.

When a task updates a field:

* a new session value is stored
* previous values remain available for tracking
* workflow history is maintained

This allows:

* audit tracking
* correction history
* rollback visibility
* validation comparison

---

# 6. Final Edit Workflow

The Final Edit task is one of the most important workflow stages.

In this stage:

* users validate extracted OCR values
* business rules are checked
* incorrect values are corrected
* mandatory fields are verified

Example fields:

* Admit Diagnosis Code
* Patient Information
* Insurance Information
* Revenue Codes
* Non-Covered Charges

---

# 7. Current Validation Process

Validation logic currently depends on:

* transformation engine rules
* hardcoded application logic
* manual review processes

Validation includes:

* positive validation
* negative validation
* mandatory field checks
* formatting validation
* business rule verification

---

# 8. Transformation Engine Dependency

The current MCP workflow heavily depends on transformation engine rules.

Each field may contain:

* Field ID
* Rule ID
* Map ID
* Execution Order

The system uses these mappings to determine:

* which validation applies
* execution sequence
* correction requirements

---

# 9. Current Challenges

## Manual Review Dependency

The workflow depends heavily on:

* Final Edit users
* Corrects users
* Critical Review users

---

## Hardcoded Validation Logic

Current validations often require:

* application code changes
* deployment updates
* QA regression testing

---

## Large QA Effort

Example:

* ~300 fields
* positive validation cases
* negative validation cases
* edge-case validations

This creates:

* hundreds of test scenarios
* large maintenance overhead

---

## Delayed Validation

Many validations happen:

* after workflow progression
* during batch processing
* during manual review

This can delay:

* claim processing
* billing clarity
* error detection

---

# 10. Non-Covered Charges Example

Example scenario:

A patient undergoes a hospital procedure.

Initially:

* hospital believes insurance covers the treatment

After claim processing:

* insurer identifies non-covered charges
* patient receives delayed billing

This happens because:

* validations occur later in workflow
* manual review delays exist
* policy interpretation may take time

---

# 11. Current Technical Components

| Component             | Purpose                     |
| --------------------- | --------------------------- |
| OCR Engine            | Extract document text       |
| XML Session Engine    | Store workflow field values |
| Transformation Engine | Rule execution              |
| Final Edit UI         | Manual validation           |
| Workflow Engine       | Task routing                |
| Database Rules        | Validation metadata         |

---

# 12. Current Architecture Limitations

| Limitation             | Impact                       |
| ---------------------- | ---------------------------- |
| Hardcoded Rules        | Low flexibility              |
| Manual Validation      | High operational effort      |
| Large QA Maintenance   | Slow releases                |
| Delayed Validation     | Poor user experience         |
| Rule Change Deployment | Increased development effort |

---

# 13. Future AI Opportunity

The current workflow creates opportunities for:

* AI-assisted validation
* dynamic rule interpretation
* near real-time claim validation
* intelligent error explanation
* reduced manual review effort

Potential future integration:

* Azure OpenAI
* Ollama
* MCP tools
* AI-based reasoning engine
* optional RAG architecture

---

# 14. Summary

The current MCP workflow successfully processes healthcare claims using:

* OCR extraction
* XML session management
* transformation engine rules
* manual validation workflows

However, the current architecture introduces:

* high manual effort
* hardcoded rule maintenance
* delayed validation cycles
* large QA overhead

These challenges create a strong opportunity for AI-assisted dynamic validation systems.
