# Azure Marketing Asset Platform

## Project Overview

This repository contains a 60-minute Azure Hands-On Challenge for deploying and operating a cloud-native Marketing Asset Platform. Students deploy a backend API and frontend web app to Azure App Service, store marketing files in Azure Blob Storage, configure application settings, and practice monitoring and troubleshooting with Application Insights.

## Business Scenario

Contoso Retail needs a cloud-native Marketing Asset Platform.

Marketing teams store campaign assets such as product images, banners, and media files in Azure Storage.

Cloud Engineers are responsible for:

- Provisioning Azure resources
- Deploying applications
- Configuring application settings
- Monitoring application health
- Troubleshooting application failures

## Architecture Overview

Marketing Users  
→ Frontend Web App (**imgweb**)  
→ Backend API (**imgapi**)  
→ Azure Blob Storage (**gallerystorage**)

Application Insights monitors the solution.

## Azure Services Used

- Azure Resource Group
- Azure Storage Account
- Blob Container
- Azure App Service (Frontend)
- Azure App Service (Backend)
- Application Insights

## Prerequisites

- Azure subscription with permission to create resources
- Azure Portal access
- .NET 8 SDK (only required if you need to rebuild deployment packages)
- PowerShell (for packaging commands)

## Repository Structure

```text
azure-marketing-asset-platform
│
├── README.md
├── docs
│   └── lab-guide.md
├── deployables
│   ├── api.zip
│   └── web.zip
├── sample-images
│   ├── laptop.jpg
│   ├── headphones.jpg
│   └── banner.png
└── src
    ├── backend
    │   └── PhotoGallery.API
    └── frontend
        └── PhotoGallery.Web
```

## Lab Files

- [deployables/api.zip](C:/Users/v-jminkoulou/Documents/-azure-cloud-native-photo-gallery/deployables/api.zip): Backend API package for the **imgapi** App Service.
- [deployables/web.zip](C:/Users/v-jminkoulou/Documents/-azure-cloud-native-photo-gallery/deployables/web.zip): Frontend web package for the **imgweb** App Service.
- [sample-images/](C:/Users/v-jminkoulou/Documents/-azure-cloud-native-photo-gallery/sample-images): Marketing campaign files to upload to Blob Storage during the lab.

## Build Instructions

### Backend

From [src/backend/PhotoGallery.API](C:/Users/v-jminkoulou/Documents/-azure-cloud-native-photo-gallery/src/backend/PhotoGallery.API):

```powershell
dotnet publish -c Release -o publish
Compress-Archive -Path publish\* -DestinationPath ..\..\..\deployables\api.zip -Force
```

### Frontend

From [src/frontend/PhotoGallery.Web](C:/Users/v-jminkoulou/Documents/-azure-cloud-native-photo-gallery/src/frontend/PhotoGallery.Web):

```powershell
dotnet publish -c Release -o publish
Compress-Archive -Path publish\* -DestinationPath ..\..\..\deployables\web.zip -Force
```

## Deployment Instructions

Students deploy:

- `api.zip` to **imgapi** (Azure App Service - backend)
- `web.zip` to **imgweb** (Azure App Service - frontend)

## Validation

1. Confirm **imgapi** is running and browse to `/swagger`.
2. Execute `GET /weatherforecast` and confirm a `200` response.
3. Open **imgweb** and confirm the homepage loads successfully.
4. Upload [sample-images/](C:/Users/v-jminkoulou/Documents/-azure-cloud-native-photo-gallery/sample-images) files to the storage container and verify blobs appear.
5. Validate Application Insights receives live telemetry from the backend app.

## Cleanup

After the lab, delete the Resource Group to avoid ongoing costs.

1. In Azure Portal, open the challenge Resource Group.
2. Select **Delete resource group**.
3. Confirm deletion.
