// Default VS template removed.
// Entry points for this project:
//   Triggers/BlobUploadTrigger.cs      — blob trigger, starts orchestration
//   Orchestrators/UbClaimOrchestrator.cs — durable orchestrator
//   Activities/ParseXmlActivity.cs      — XML → raw fields
//   Activities/ResolveSessionsActivity.cs — latest session per field
//   Activities/InjectRulesActivity.cs   — rule metadata from SQL
//   Activities/SaveCosmosActivity.cs    — save JSON document to Cosmos DB

namespace df_ub_process;