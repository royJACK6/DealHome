using Azure.Storage.Blobs;
using DealHome.BLL.Interfaces;
using DealHome.DAL;
using DealHome.DAL.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

public class PictureService : IPictureService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly DealHomeDbContext _context;
    private const string PICTURES_CONTAINER = "dealhome-container";

    public PictureService(BlobServiceClient blobServiceClient, DealHomeDbContext context)
    {
        _blobServiceClient = blobServiceClient;
        _context = context;
    }

    public async Task<Picture> UploadProductPictureAsync(int productId, IFormFile file)
    {
        var uniqueBlobName = $"products/{productId}/{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";

        var blobContainerClient = _blobServiceClient.GetBlobContainerClient(PICTURES_CONTAINER);

        var blobClient = blobContainerClient.GetBlobClient(uniqueBlobName);

        using var stream = file.OpenReadStream();
        await blobClient.UploadAsync(stream, overwrite: true);

        var picture = new Picture
        {
            BlobName = uniqueBlobName,
            UploadName = file.FileName,
            ProductId = productId,
            ContainerName = PICTURES_CONTAINER,
            ContentType = file.ContentType,
            FileSize = file.Length,
            UploadDate = DateTime.UtcNow,
            BlobUrl = blobClient.Uri.ToString()
        };

        _context.Picture.Add(picture);
        await _context.SaveChangesAsync();

        return picture;
    }

    public async Task<List<Picture>> GetProductPicturesAsync(int productId)
    {
        return await _context.Picture
            .Where(p => p.ProductId == productId)
            .OrderBy(p => p.UploadDate)
            .Include(p => p.Product)
            .ToListAsync();
    }

    public async Task<Stream> GetPictureStreamAsync(int pictureId)
    {
        var picture = await _context.Picture.FindAsync(pictureId);
        if (picture == null) return null;

        var blobContainerClient = _blobServiceClient.GetBlobContainerClient(picture.ContainerName);
        var blobClient = blobContainerClient.GetBlobClient(picture.BlobName);

        var response = await blobClient.DownloadAsync();
        return response.Value.Content;
    }

    public async Task<bool> DeletePictureAsync(int pictureId)
    {
        var picture = await _context.Picture.FindAsync(pictureId);
        if (picture == null) return false;

        // Elimina dal Blob Storage
        var blobContainerClient = _blobServiceClient.GetBlobContainerClient(picture.ContainerName);
        var blobClient = blobContainerClient.GetBlobClient(picture.BlobName);
        await blobClient.DeleteIfExistsAsync();

       
        _context.Picture.Remove(picture);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<Picture> GetPictureAsync(int pictureId)
    {
        return await _context.Picture
            .Include(p => p.Product)
            .FirstOrDefaultAsync(p => p.Id == pictureId);
    }
}