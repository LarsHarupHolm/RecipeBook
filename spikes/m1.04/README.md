# M1.04 Azure infrastructure review

## Availability and retail rates · 2026-12-04

The Free Trial subscription retains the bootstrap in West Europe (`westeurope`). Application resources default to the owner-approved Sweden Central region (`swedencentral`). The [regional comparison](#alternative-eu-regions--2026-12-04) gives the Sweden Central cost estimate. West Europe rates below are the original planning baseline.

| Component | Evidence and planning assumption |
|---|---|
| Linux App Service F1 | DKK 0 for the plan. Microsoft lists 60 CPU minutes per day, 1 GB RAM, 1 GB storage and no SLA, and states that production workloads on F1 are unsupported. Microsoft's Linux quickstart documents .NET 10. Confirm regional Linux F1, runtime and subscription quota before any spike. Review F1's support limitation before eventual production use. [Linux pricing](https://azure.microsoft.com/en-us/pricing/details/app-service/linux/) · [.NET quickstart](https://learn.microsoft.com/en-us/azure/app-service/quickstart-dotnetcore) |
| SQL Database General Purpose serverless Gen5 | Eligible new databases get 100,000 vCore-seconds, 32 GB data and 32 GB backup storage each month. The draft selects `AutoPause`, 0.5 minimum and 1 maximum vCore, a 32 GiB data maximum and seven-day locally redundant PITR. Azure manages the fixed 15-minute idle pause. If the monthly allowance runs out, database-backed features are unavailable until the next monthly reset. [SQL free tier](https://learn.microsoft.com/en-us/azure/azure-sql/database/free-tier#considerations-and-limitations) |
| Blob Storage | StorageV2 Standard Hot LRS with private containers and seven-day blob and container soft delete. Retained deleted data, operations and applicable outbound transfer affect charges. LRS and soft delete provide limited recovery coverage. [Blob pricing](https://azure.microsoft.com/en-us/pricing/details/storage/blobs/) |
| Key Vault Standard | Software-protected RSA key for the Blob-hosted Data Protection key ring. Account for key operations and review rotation costs separately. Preserve prior key versions needed to unwrap the ring. [Key Vault pricing](https://azure.microsoft.com/en-us/pricing/details/key-vault/) |
| Cost Management | The subscription-level actual-cost budget is DKK 10 per calendar month with alerts at 50%, 80% and 100%, equivalent to DKK 5, 8 and 10. Alerts can lag usage and spending can exceed the target. [Budget setup and permissions](https://learn.microsoft.com/en-us/azure/cost-management-billing/costs/tutorial-acm-create-budgets) |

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

[bootstrap.bicep](bootstrap.bicep) targets the subscription. It owns the West Europe resource group tags and monthly subscription budget. The owner notification email is a secure parameter. Use Azure CLI to register the four approved providers. For a bootstrap run, use `az deployment sub validate` and `az deployment sub what-if` with `--location westeurope`, the bootstrap template and a private parameters file. Check that the preview includes only the approved group and budget before using `az deployment sub create` with the same inputs. Reuse the deployed budget start date on subsequent runs.

[main.bicep](main.bicep) targets an existing resource group. The draft defines F1, a system-assigned app identity, Entra-only SQL administration, the free-tier database with monthly allowance auto-pause, private Blob containers and a vault with RBAC and purge protection. Delete locks cover the SQL server, storage account and vault. The initial SQL firewall has no allow rules. The draft requires explicit names and an Entra admin group. Keep real inputs outside tracked files.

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

Inventory the approved resources and charges. Remove temporary firewall access and elevated grants immediately after the test. The owner decides whether to retain or delete the resources. Before approved deletion, verify the subscription, group, resource ownership and synthetic-only data. For a dedicated spike group, remove the named locks and delete the approved group. For a shared group, delete only the approved resources and restore protection on anything retained. Remove spike-only role assignments and federation outside the deleted scope. Manage the subscription budget independently from application cleanup. Account for Blob and vault retention and a vault name remaining reserved during soft delete with purge protection. Verify the resulting resource inventory and review Cost Management after usage reporting catches up.

## Verification · 2026-12-04

`az bicep build --file spikes/m1.04/main.bicep --stdout` verified the early draft with Bicep 0.49.2. The early draft had `useFreeLimit: true`, `freeLimitExhaustionBehavior: 'AutoPause'`, local backup redundancy, the 32 GiB data maximum and the idle override that was later removed.

| Check | Actual result |
|---|---|
| Subscription and providers | ARM confirmed the owner-approved enabled Free Trial subscription and DKK billing currency. Azure CLI registered Microsoft.Web, Microsoft.Sql, Microsoft.Storage and Microsoft.KeyVault and verified all four as `Registered`. |
| Target group and permissions | Azure CLI created `rg-recipebook-prod` in West Europe with `project=RecipeBook` and `environment=production` before the IaC clarification. The bootstrap includes that same group. The group permissions GET included wildcard management actions for the caller. Future runtime identities and data-plane access remain untested. |
| Bootstrap build, validate, what-if and deployment | Bicep compiled. Subscription ARM validation returned `Succeeded`. What-if reported `Create` for the budget and `Deploy` for the existing group. Subscription deployment returned `Succeeded`. Readback confirmed an empty group, and a DKK 10 monthly cost budget with enabled actual thresholds at 50%, 80% and 100% and the intended private recipient. The budget starts 2026-12-01 and Azure set its default end date to 2036-12-01. |
| `az appservice list-locations --sku F1 --linux-workers-enabled`, Linux runtime catalog and regional usage GET | West Europe and North Europe appeared in the Linux F1 catalog. The Linux runtime catalog listed `DOTNETCORE:10.0` as active. West Europe returned only a wildcard quota of 0 with 0 used. North Europe reported an explicit F1 limit of 0 with 0 used. |
| `az sql db list-editions --edition GeneralPurpose --vcores 1` per region and SQL subscription usages GET | Both catalogs showed `GP_S_Gen5_1` with `Available=False`. In West Europe, `SubscriptionFreeDatabaseCount` and `FreeLimitQuota` each reported 0 used of 1, and regional SQL vCore usage reported 0 of 10. North Europe returned the same free-limit and regional vCore figures. The free allowance is available in quota metadata, and the selected SKU remains unavailable. [SQL usage endpoint](https://learn.microsoft.com/en-us/rest/api/sql/subscription-usages/get?view=rest-sql-2025-01-01) |
| Microsoft.Storage SKU GET and `az provider show --namespace Microsoft.KeyVault` | Storage listed StorageV2 Standard_LRS in West Europe with an empty restriction list. Key Vault provider metadata listed vaults in West Europe and the version used by the draft. Standard is priced in the regional catalog. Provider-level deployability requires validation. |
| Application ARM validate and what-if | Both used `ProviderNoRbac`, synthetic globally unique candidate names and a placeholder Entra group. West Europe returned `RequestDisallowedByAzure` for App Service, SQL, Storage and Key Vault because the region is currently closed to new customers. West Europe template-level validation returned `Succeeded`. For the read-only North Europe comparison, resource location was North Europe and the target group stayed in West Europe. Both provider-level checks returned `SubscriptionIsOverQuotaForSku` for F1, with 1 instance required and a limit of 0. |

## Alternative EU regions · 2026-12-04

The read-only comparison used the existing Free Trial subscription and empty West Europe resource group. Both `az deployment group validate` and `az deployment group what-if` used `--validation-level ProviderNoRbac`, region-specific resource locations, synthetic candidate names and a placeholder Entra group.

| Region | App Service usage GET | SQL Gen5 serverless objectives | Application provider validation and what-if |
|---|---|---|---|
| Sweden Central | Wildcard 0 used / 0 limit, with no F1-specific row | 1 and 2 vCores available. 4 vCores unavailable. | Both exited 0. What-if showed 14 intended creates with no unsupported changes. |
| Germany West Central | F1 0 used / 0 limit | 1, 2 and 4 vCores unavailable. | Both failed with `SubscriptionIsOverQuotaForSku` for F1. |
| France Central | F1 0 used / 0 limit | 1 and 2 vCores available. 4 vCores unavailable. | Both failed with `SubscriptionIsOverQuotaForSku` for F1. |
| Poland Central | F1 0 used / 0 limit | 1, 2 and 4 vCores unavailable. | Both failed with `SubscriptionIsOverQuotaForSku` for F1. |

`az appservice list-locations --sku F1 --linux-workers-enabled` listed all four locations. SQL usage GET returned 0 of 1 free-limit usage and 0 of 10 regional vCores in each region. These are readings for the same subscription and show no consumption. `az sql db list-editions --edition GeneralPurpose --vcores` with 1, 2 and 4 supplied the availability flags. The Storage SKU GET listed StorageV2 Standard_LRS without SKU restrictions, and Key Vault provider metadata listed vaults in all four regions. The positive Sweden preflight is stronger evidence for this template than the wildcard quota response alone. A deployable F1 quota still needs confirmation with final inputs.

The public Azure Retail Prices API returned the following DKK consumption meters at the zero minimum tier. The monthly estimate uses the same workload and exclusions as the West Europe example. In all four regions Key Vault Standard operations are DKK 0.204395 per 10,000 and automated key rotation is DKK 6.813150 per rotation. The estimates assume Linux F1 and an eligible SQL free-tier database with `AutoPause`. [Retail Prices API](https://learn.microsoft.com/en-us/rest/api/cost-management/retail-prices/azure-retail-prices)

| Region | Hot LRS DKK/GB-month | Writes DKK/10,000 | Reads DKK/10,000 | Illustrative DKK/month |
|---|---:|---:|---:|---:|
| Sweden Central | 0.125362 | 0.340658 | 0.027253 | 0.71 |
| Germany West Central | 0.133538 | 0.367910 | 0.029297 | 0.75 |
| France Central | 0.130812 | 0.401976 | 0.032022 | 0.75 |
| Poland Central | 0.133538 | 0.367910 | 0.029297 | 0.75 |

Microsoft documents General Purpose Gen5 serverless at 2 vCores with the free limit enabled and `AutoPause`, and a fixed 15-minute idle pause independent of monthly exhaustion. Sweden's available 1- and 2-vCore objectives were previewed with temporary copies that omit `autoPauseDelay` and preserve the free-limit properties. [SQL free-tier configuration and limitations](https://learn.microsoft.com/en-us/azure/azure-sql/database/free-tier#considerations-and-limitations)

Both temporary copies passed provider validation and what-if. Each SQL preview showed `Create`, `useFreeLimit: true`, `freeLimitExhaustionBehavior: 'AutoPause'` and no idle-delay override. The preview showed the Gen5 serverless SKU family and name without the numeric capacity. The 2-vCore option shares the same free allowance and can consume it faster under load. Retain the 1-vCore objective as the first choice.

The owner approved Sweden Central for the application, the 1-vCore objective and the provider-managed idle pause. Keep the existing West Europe bootstrap group. The evaluation's resource inventory check returned an empty group.

## Approved Sweden Central preflight · 2026-12-04

Both Bicep templates compiled. Inspection of the application ARM JSON confirmed the Sweden Central default, 1-vCore Gen5 serverless SQL, `useFreeLimit: true`, monthly `AutoPause`, no idle override, local backup redundancy and the 32 GiB data maximum.

The final preflight used the documented application resource names and the actual owner-approved SQL administrator group. Azure CLI verified it is a security group and confirmed the signed-in owner is both a member and an owner. The ARM parameters file is stored in the user's local application data outside the repository.

`az deployment group validate` returned `Succeeded` and `az deployment group what-if` exited 0. Both used the same private parameters file, `ProviderNoRbac` and incremental mode against the existing `rg-recipebook-prod` group. What-if reported 14 expected creates with no unsupported changes. All resources with an explicit location showed Sweden Central. The SQL preview showed Gen5 serverless, `useFreeLimit: true`, `freeLimitExhaustionBehavior: 'AutoPause'` and no idle override. `az resource list --resource-group rg-recipebook-prod` returned an empty list after both checks.

The planning and preflight checks for M1.04 are complete. Sweden Central's F1 wildcard quota response and the limits of F1 remain relevant to the later live smoke test. Request explicit owner approval before application provisioning.
