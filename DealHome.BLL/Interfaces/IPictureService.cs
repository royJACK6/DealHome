using DealHome.DAL.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DealHome.BLL.Interfaces
{
    public interface IPictureService
    {
        Task<Picture> UploadProductPictureAsync(int productId, IFormFile file);
        Task<List<Picture>> GetProductPicturesAsync(int productId);
        Task<Stream> GetPictureStreamAsync(int pictureId);
        Task<bool> DeletePictureAsync(int pictureId);
        Task<Picture> GetPictureAsync(int pictureId);
    }
}
