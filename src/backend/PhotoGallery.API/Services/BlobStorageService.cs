using Azure.Storage.Blobs;
using PhotoGallery.API.Models;

namespace PhotoGallery.API.Services;

public class BlobStorageService
{
    private readonly BlobContainerClient _containerClient;

    public BlobStorageService(IConfiguration configuration)
    {
        var connectionString =
            configuration["StorageConnectionString"];

        _containerClient = new BlobContainerClient(
            connectionString,
            "images");
    }
}