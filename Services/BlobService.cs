using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

public class BlobService
{
    private readonly BlobContainerClient _containerClient;

    public BlobService(IConfiguration configuration)
    {
        var connectionString = configuration["ConnectionStrings:AzureBlobStorage"];
        _containerClient = new BlobContainerClient(connectionString, "images");
    }

    public async Task<string> UploadFileAsync(IFormFile file)
    {
        var blobName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

        var blobClient = _containerClient.GetBlobClient(blobName);

        using (var stream = file.OpenReadStream())
        {
            await blobClient.UploadAsync(stream, new BlobHttpHeaders
            {
                ContentType = file.ContentType
            });
        }

        return blobClient.Uri.ToString();
    }
}