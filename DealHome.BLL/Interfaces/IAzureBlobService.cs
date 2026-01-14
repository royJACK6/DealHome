namespace DealHome.BLL.Interfaces
{
    public interface IAzureBlobService
    {
        Task<Stream> GetBlobAsync(string blobName);
        Task<List<string>> GetAllBlobsAsync();
        Task<bool> UploadAsync(string blobName, Stream fileName);
        Task<bool> UpdateBlobAsync(string blobName, Stream newFileStream);
        Task<bool> DeleteBlobAsync(string blobName);
    }
}