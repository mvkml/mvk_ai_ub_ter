# MCP-AI-TER — Product Roadmap
**Project:** MCP-AI-TER (AI-Assisted Transformation Engine Rule Validation Platform)
**Domain:** Healthcare Claims — UB Form Validation
**Last Updated:** 2026-06-01

---

## Vision
Transform hardcoded transformation engine rule validation into an intelligent,
dynamic AI reasoning system — reducing claim validation from days to seconds,
eliminating surprise billing, and replacing 700+ manual QA scenarios with
AI-powered confidence-based automation.

---

## Phase 1 — Foundation (Sprint 1–2)
**Goal:** Working end-to-end pipeline for a single UB field with real LLM validation.

| Epic | Items | Outcome |
|------|-------|---------|
| E01 — XML Engine | E01-01 to E01-06 | XML uploaded → Azure Function → JSON payload with latest session |
| E02 — Rule Engine | E02-01 to E02-06 | Rule DB seeded → rule injected into JSON payload |
| E03 — AI Engine | E03-01 to E03-06 | LLM validates one field → returns isValidated + confidenceScore |

**Done When:** Upload a UB XML → get back AI validation result for OCRAdmitDiagCode with confidence score.

---

## Phase 2 — Full Validation Engine (Sprint 3–4)
**Goal:** Validate all 4 core UB fields. HITL routing live. MCP tool integration complete.

| Epic | Items | Outcome |
|------|-------|---------|
| E03 — AI Engine | E03-07 to E03-10 | HITL routing — auto / optional / mandatory review |
| E04 — MCP Tools | E04-01 to E04-06 | LLM calls MCP tools dynamically at runtime |
| E02 — Rule Engine | E02-07 to E02-08 | Execution order enforced across fields |

**Core Fields:**
- OCRAdmitDiagCode — ICD format validation
- OCRMemberID — length and format validation
- OCRRevenueCode — allowed code validation
- OCRNonCoveredCharges — insurance policy business rule validation

**Done When:** Full validation payload for a real UB claim processed with HITL routing active.

---

## Phase 3 — Dashboard & Governance (Sprint 5–6)
**Goal:** Human reviewers can see results, override decisions, and monitor accuracy.

| Epic | Items | Outcome |
|------|-------|---------|
| E06 — Dashboard | E06-01 to E06-08 | Validation results + HITL review UI + monitoring page |
| E07 — Governance | E07-01 to E07-06 | LangFuse, App Insights, hallucination detection, audit log |

**Done When:** A reviewer can open the dashboard, see all field validation results, and approve/override AI decisions.

---

## Phase 4 — RAG & Scale (Sprint 7+)
**Goal:** Policy document evidence retrieval. Scale to 250,000 claims/day target.

| Epic | Items | Outcome |
|------|-------|---------|
| E05 — RAG | E05-01 to E05-06 | Insurance policy PDFs indexed. LLM retrieves evidence for complex validations. |
| E07 — Governance | E07-07 to E07-08 | Power BI metrics dashboard. Regression test suite for accuracy. |

**Done When:** Non-covered charge validation references actual policy document evidence. Accuracy >= 96%.

---

## Target Metrics (from enterprise monitoring design)

| Metric | Target |
|--------|--------|
| Claims processed per day | 250,000 |
| Average confidence score | >= 0.91 |
| Escalation rate (human review) | <= 12% |
| Validation accuracy | >= 96% |
| Hallucination alerts per day | <= 3 |
| Validation latency (per field) | < 2 seconds |

---

## Tech Stack Summary

| Layer | Technology |
|-------|-----------|
| XML Upload | Azure Blob Storage |
| Processing | Azure Function v4 (Python) |
| Rule Storage | SQL Server / Azure SQL |
| LLM | Azure OpenAI GPT-4o / Ollama (fallback) |
| MCP Tools | FastMCP (Python) |
| RAG | Azure AI Search (Phase 4) |
| Dashboard | React.js / Streamlit |
| Observability | LangFuse + Application Insights + Azure Monitor |
| CI/CD | Azure DevOps |
