using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using DealHome.BLL.Interfaces;

namespace DealHome.BLL.Services
{
    public class AzureBlobService : IAzureBlobService
    {
        private readonly BlobServiceClient _blobServiceClient;

        private const string DEFAULT_CONTAINER = "dealhome-container";

        public AzureBlobService(BlobServiceClient blobServiceClient)
        {
            _blobServiceClient = blobServiceClient;
        }

        public async Task<Stream> GetBlobAsync(string blobName)
        {
            var blobContainerClient = _blobServiceClient.GetBlobContainerClient(DEFAULT_CONTAINER);
            var blobClient = blobContainerClient.GetBlobClient(blobName);

            var response = await blobClient.DownloadAsync();
            return response.Value.Content;
        }
        public async Task<List<string>> GetAllBlobsAsync()
        {
            var blobContainerClient = _blobServiceClient.GetBlobContainerClient(DEFAULT_CONTAINER);
            var blobs = new List<string>();

            await foreach (BlobItem blobItem in blobContainerClient.GetBlobsAsync())
            {
                blobs.Add(blobItem.Name);
            }

            return blobs;
        }
        public async Task<bool> UploadAsync(string blobName, Stream fileStream)
        {
            var blobContainerClient = _blobServiceClient.GetBlobContainerClient(DEFAULT_CONTAINER);

            await blobContainerClient.CreateIfNotExistsAsync();

            var blobClient = blobContainerClient.GetBlobClient(blobName);
            var response = await blobClient.UploadAsync(fileStream, overwrite: true);
            return true;
        }
        public async Task<bool> UpdateBlobAsync(string blobName, Stream newFileStream)
        {
            var blobContainerClient = _blobServiceClient.GetBlobContainerClient(DEFAULT_CONTAINER);
            var blobClient = blobContainerClient.GetBlobClient(blobName);

            await blobClient.UploadAsync(newFileStream, overwrite: true);
            return true;
        }
        public async Task<bool> DeleteBlobAsync(string blobName)
        {
            var blobContainerClient = _blobServiceClient.GetBlobContainerClient(DEFAULT_CONTAINER);
            var blobClient = blobContainerClient.GetBlobClient(blobName);

            await blobClient.DeleteAsync();
            return true;
        }
    }
}