targetScope = 'subscription'

@description('First day of the budget start month in UTC.')
param budgetStartDate string

@description('Owner email address for actual-cost alerts.')
@secure()
param budgetContactEmail string

resource resourceGroup 'Microsoft.Resources/resourceGroups@2024-03-01' = {
  name: 'rg-recipebook-prod'
  location: 'westeurope'
  tags: {
    project: 'RecipeBook'
    environment: 'production'
  }
}

resource budget 'Microsoft.Consumption/budgets@2024-08-01' = {
  name: 'budget-recipebook-monthly'
  properties: {
    amount: 10
    category: 'Cost'
    timeGrain: 'Monthly'
    timePeriod: {
      startDate: budgetStartDate
    }
    notifications: toObject(
      [50, 80, 100],
      threshold => 'Actual_${threshold}',
      threshold => {
        enabled: true
        operator: 'GreaterThanOrEqualTo'
        threshold: threshold
        thresholdType: 'Actual'
        contactEmails: [budgetContactEmail]
      }
    )
  }
}
