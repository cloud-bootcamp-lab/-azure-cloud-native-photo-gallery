# Azure Hands-On Challenge Lab Guide  
## Azure Marketing Asset Platform (60 Minutes)

## Phase 1: Create Foundation

### 1. Create Resource Group

In Azure Portal, create a Resource Group in your preferred region (example: `rg-marketing-assets`).

### 2. Create Storage Account

Create a Storage Account (example: `gallerystorage`) in the new Resource Group.

### 3. Create Blob Container

In the Storage Account, create a Blob container named `images`.

### 4. Upload Marketing Assets

Upload these files from [sample-images/](C:/Users/v-jminkoulou/Documents/-azure-cloud-native-photo-gallery/sample-images):

- `laptop.jpg`
- `headphones.jpg`
- `banner.png`

## Phase 2: Deploy Backend API

### 1. Create App Service

Create an Azure App Service named **imgapi** (Linux or Windows, .NET 8 runtime).

### 2. Configure Application Setting

In **imgapi** > Configuration, add:

- `StorageConnectionString` = `<your-storage-account-connection-string>`

Save and restart the app.

### 3. Deploy API Package

Deploy [deployables/api.zip](C:/Users/v-jminkoulou/Documents/-azure-cloud-native-photo-gallery/deployables/api.zip) to **imgapi** using App Service Deployment Center / ZIP deploy.

### 4. Validate Swagger

Open:

`https://imgapi.azurewebsites.net/swagger`

### 5. Execute GET /weatherforecast

From Swagger, run `GET /weatherforecast` and verify `200 OK`.

## Phase 3: Deploy Frontend Application

### 1. Create App Service

Create an Azure App Service named **imgweb** with .NET 8 runtime.

### 2. Configure Application Setting

In **imgweb** > Configuration, add:

- `ApiUrl` = `https://imgapi.azurewebsites.net`

Save and restart the app.

### 3. Deploy Frontend Package

Deploy [deployables/web.zip](C:/Users/v-jminkoulou/Documents/-azure-cloud-native-photo-gallery/deployables/web.zip) to **imgweb**.

### 4. Validate Homepage

Open:

`https://imgweb.azurewebsites.net`

Confirm the homepage loads successfully.

## Phase 4: Monitor and Troubleshoot

### 1. Create Application Insights

Create an Application Insights resource (workspace-based).

### 2. Connect Application Insights to imgapi

In **imgapi** > Environment variables / Configuration, add:

- `APPLICATIONINSIGHTS_CONNECTION_STRING` = `<app-insights-connection-string>`

Restart **imgapi**.

### 3. Generate Traffic

Call `GET /weatherforecast` repeatedly from Swagger or browser to generate requests.

### 4. View Live Metrics

In Application Insights, open **Live Metrics** and verify incoming request telemetry.

### 5. Simulate Failures

Perform one or more controlled failure scenarios:

- Stop the **imgapi** App Service and reload **imgweb**
- Set an invalid `StorageConnectionString` value and restart **imgapi**
- Trigger repeated API requests while backend is unavailable

### 6. Investigate Failures

Use Application Insights:

- **Failures** blade for exception/request failures
- **Transaction Search** for failed calls
- **Application Map** to observe dependency flow

### 7. Analyze Metrics

Review:

- Request rate
- Failed request count
- Response time

### 8. Complete Troubleshooting Challenge

Challenge objective:

1. Identify root cause of a failed request.
2. Fix configuration or service state.
3. Re-test and verify healthy telemetry in Live Metrics.
