# M1.04 Azure infrastructure review

## Availability and retail rates · 2026-12-04

West Europe (`westeurope`) is the candidate region. Microsoft publishes regional meters for the selected SQL, Blob and Key Vault configurations. Meter availability is price evidence. Subscription eligibility, provider registration, policy, quota and deployable capacity require authenticated checks.

| Component | Evidence and planning assumption |
|---|---|
| Linux App Service F1 | DKK 0 for the plan. Microsoft lists 60 CPU minutes per day, 1 GB RAM, 1 GB storage and no SLA, and states that production workloads on F1 are unsupported. Microsoft's Linux quickstart documents .NET 10. Confirm regional Linux F1, runtime and subscription quota before any spike. Review F1's support limitation before eventual production use. [Linux pricing](https://azure.microsoft.com/en-us/pricing/details/app-service/linux/) · [.NET quickstart](https://learn.microsoft.com/en-us/azure/app-service/quickstart-dotnetcore) |
| SQL Database General Purpose serverless Gen5 | Eligible new databases get 100,000 vCore-seconds, 32 GB data and 32 GB backup storage each month. The draft selects `AutoPause`, 0.5 minimum and 1 maximum vCore, 60 minutes to idle auto-pause, a 32 GiB data maximum and seven-day locally redundant PITR. Microsoft pauses the database until the next monthly reset if the free allowance runs out. Database-backed features will be unavailable during that period. Verify the offer, capacity and backup settings on the target subscription. [SQL free tier](https://learn.microsoft.com/en-us/azure/azure-sql/database/free-tier) |
| Blob Storage | StorageV2 Standard Hot LRS with private containers and seven-day blob and container soft delete. Retained deleted data, operations and applicable outbound transfer affect charges. LRS and soft delete provide limited recovery coverage. [Blob pricing](https://azure.microsoft.com/en-us/pricing/details/storage/blobs/) |
| Key Vault Standard | Software-protected RSA key for the Blob-hosted Data Protection key ring. Account for key operations and review rotation costs separately. Preserve prior key versions needed to unwrap the ring. [Key Vault pricing](https://azure.microsoft.com/en-us/pricing/details/key-vault/) |
| Cost Management | Plan an actual-cost monthly budget scoped to the production resource group, or an applicable billing scope if required. Confirm supported scope, billing currency, amount and an owner-controlled email before setting it up. Set DKK 10 or the agreed billing-currency equivalent, with 50%, 80% and 100% alerts. In DKK those are 5, 8 and 10. Alerts can lag usage and spending can exceed the target. [Budget setup and permissions](https://learn.microsoft.com/en-us/azure/cost-management-billing/costs/tutorial-acm-create-budgets) |

These are public consumption retail rates in DKK for West Europe. Agreement pricing, taxes and applicable transfer charges may affect the bill. Reproduce the lookup against the Retail Prices API with `api-version=2023-01-01-preview`, `currencyCode='DKK'` and the OData filter `armRegionName eq 'westeurope' and priceType eq 'Consumption'`, narrowed by the product and meter below. Use the zero minimum tier. [Retail Prices API](https://learn.microsoft.com/en-us/rest/api/cost-management/retail-prices/azure-retail-prices)

| Product and meter | DKK per unit |
|---|---:|
| SQL Database General Purpose serverless free tier | 0 within the monthly allowance, with pause at exhaustion |
| General Block Blob v2 / Hot LRS Data Stored | 0.133538 per GB-month |
| General Block Blob v2 / Hot LRS Write Operations or LRS List and Create Container Operations | 0.367910 per 10,000 |
| General Block Blob v2 / Hot Read Operations | 0.029297 per 10,000 |
| Key Vault Standard / Operations | 0.204395 per 10,000 |
| Key Vault Standard / Automated Key Rotation | 6.813150 per rotation |

An illustrative month with 5 GB of blobs, 1,000 writes, 10,000 reads, 1,000 standard vault operations and SQL within its allowance costs about DKK 0.75 before tax, egress, rotation and other operations. SQL is budgeted at DKK 0 under the approved free-tier configuration. Separate recovery operations such as a restore to a new paid database still require owner approval. At a hypothetical billed 0.5 vCore, the allowance covers about 55.6 unpaused hours. Actual billing depends on CPU and memory use, the auto-pause delay and connections that prevent auto-pause. Track remaining free usage and actual charges during the later spike. Avoid SQL polling and SQL-backed liveness checks.

## Draft and permission review

[main.bicep](main.bicep) targets a previously approved resource group. The draft defines F1, a system-assigned app identity, Entra-only SQL administration, the free-tier database with monthly allowance auto-pause, private Blob containers and a vault with RBAC and purge protection. Delete locks cover the SQL server, storage account and vault. The initial SQL firewall has no allow rules. The draft requires explicit names and an Entra admin group at validation time. Keep real inputs outside tracked files. Configure the budget in Cost Management once the billing scope, currency and recipient are confirmed.

| Actor | Proposed minimum scope |
|---|---|
| Review operator | Read resource and provider metadata and cost data at the applicable scopes. Use an existing authorized resource group for ARM validation and what-if with `ProviderNoRbac`, plus the required ARM deployment preview actions. |
| Provisioning operator | In a separate approved operation, grant the resource-group deployment and resource write actions needed by the draft. Have the owner or a narrowly delegated operator handle lock management, scoped Azure RBAC assignments and the budget. Budget creation requires Cost Management Contributor or equivalent budget write permission at the chosen scope. |
| App managed identity | SQL contained user with only required table-level DML. Scope Storage Blob Data Contributor to each of the three application containers. Scope Key Vault Crypto Service Encryption User to the Data Protection key for metadata, wrap and unwrap. An authorized key operator creates and rotates the key. |
| Release and migration | Use protected-environment GitHub OIDC scoped to the web app for deployment. Give a separate migration principal the SQL DDL and data permissions required by reviewed migrations. Give the firewall operator only the explicit SQL firewall permissions, and remove temporary runner access on success or failure. |

Review the proposed assignments against current [Azure built-in roles](https://learn.microsoft.com/en-us/azure/role-based-access-control/built-in-roles), [ARM validation permissions](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/deploy-what-if) and [budget permissions](https://learn.microsoft.com/en-us/azure/cost-management-billing/costs/tutorial-acm-create-budgets). Actual assignments and effective access require subscription review.

## Checks before provisioning

1. With the owner signed in to the intended subscription, check `az appservice list-locations --sku F1 --linux-workers-enabled`, `az webapp list-runtimes --os linux` and `az sql db list-editions --location westeurope --edition GeneralPurpose`. Confirm F1 quota, `DOTNETCORE:10.0`, SQL free-offer availability and remaining slots in the portal. Check StorageV2 Standard_LRS and Key Vault Standard, name availability, provider registrations, policy, and agreement pricing and budget support. [App Service CLI](https://learn.microsoft.com/en-us/cli/azure/appservice)
2. Resolve how to restrict SQL to App Service outbound addresses on F1 and handle address changes. Use narrow firewall rules and verify managed identity and auto-pause in the authorized M1.05 spike. Escalate if F1 is unavailable, the firewall model is infeasible, or a different SKU is required.
3. Where an existing resource group and the required permissions are available, run `az deployment group validate` and `az deployment group what-if` against the draft with `--validation-level ProviderNoRbac`, incremental mode for what-if, and private parameters. Review all changes, including F1, SQL free-limit properties, `AutoPause` at free-limit exhaustion, locks and the resource inventory. If a target group must be created first, obtain explicit approval before creating it and run the checks before applying the draft. [ARM CLI](https://learn.microsoft.com/en-us/cli/azure/deployment/group)
4. Request explicit owner approval before provisioning. Include the subscription and region, resource inventory, the F1 support limitation, cost estimate, SQL availability after free-limit exhaustion, budget scope and recipient, scoped permissions and cleanup plan. Any paid SKU change or new paid service requires its own owner approval.

## Cleanup after an authorized synthetic spike

Inventory the approved resources and charges. Remove temporary firewall access and elevated grants immediately after the test. The owner decides whether to retain or delete the resources. Before approved deletion, verify the subscription, group, resource ownership and synthetic-only data. For a dedicated spike group, remove the named locks and delete the approved group. For a shared group, delete only the approved resources and restore protection on anything retained. Remove spike-only budgets, role assignments and federation that live outside the deleted scope. Account for Blob and vault retention and a vault name remaining reserved during soft delete with purge protection. Verify the resulting resource inventory and review Cost Management after usage reporting catches up.

## Verification · 2026-12-04

`az bicep build --file spikes/m1.04/main.bicep --stdout` exited 0 with no diagnostics using Bicep 0.49.2. The compiled SQL resource has `useFreeLimit: true`, `freeLimitExhaustionBehavior: 'AutoPause'`, 60-minute idle auto-pause, local backup redundancy and the 32 GiB data maximum.

| Read-only check | Actual result |
|---|---|
| `az account show` and ARM subscription GET | AzureCloud, enabled, Free Trial quota type. Confirm the selected subscription is the intended target. |
| `az appservice list-locations --sku F1 --linux-workers-enabled` and `az webapp list-runtimes --os linux` | West Europe and North Europe were in the location results. The Linux runtime catalog listed `DOTNETCORE:10.0` as active. The West Europe Microsoft.Web usage GET failed because the provider did not recognize the subscription and suggested registering it. F1 deployment quota remains unverified. |
| `az sql db list-editions --location westeurope --service-objective GP_S_Gen5_1 --available` and West Europe `SubscriptionFreeDatabaseCount` GET | Both returned `SubscriptionNotFound`. The Azure Resource Manager resource list returned no visible SQL databases. The free offer and remaining slots require confirmation through SQL usage metadata or the portal's free offer flow. [SQL usage endpoint](https://learn.microsoft.com/en-us/rest/api/sql/subscription-usages/get?view=rest-sql-2025-01-01) |
| Microsoft.Storage SKU GET and `az provider show --namespace Microsoft.KeyVault` | Storage listed StorageV2 Standard_LRS in West Europe with an empty restriction list. Key Vault provider metadata listed vaults in West Europe and the version used by the draft. Standard is priced in the regional catalog. Provider-level deployability requires validation. |
| `az provider list` | Microsoft.Web, Microsoft.Sql, Microsoft.Storage and Microsoft.KeyVault were `NotRegistered`. Microsoft.Authorization, Microsoft.Consumption and Microsoft.CostManagement were registered. |
| Subscription billing property and budgets GET | Billing currency was DKK. The subscription budget list succeeded and was empty. Group-level budget scope and notification recipient still require review. |
| Subscription permissions GET, `az group list` and `az group exists --name rg-recipebook-prod` | The caller's subscription permissions included wildcard management actions. The group list was empty and the proposed group did not exist. Effective policy and permissions for the target group and future identities are unverified. ARM validation and what-if were skipped because there was no authorized target group. |

Confirm the intended subscription and West Europe, the budget scope and recipient, and how to proceed with unregistered providers and the missing resource group. Obtain explicit owner approval before provider registration, group creation or provisioning. The read-only review made no Azure configuration changes.
