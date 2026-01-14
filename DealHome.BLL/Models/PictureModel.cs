using DealHome.DAL.Entities;

namespace DealHome.BLL.Models
{
    public class PictureModel
    {
        public int Id { get; set; }
        public string BlobName { get; set; }
        public string UploadName { get; set; }
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        // Container 
        public string ContainerName { get; set; } = "dealhome-container";
        public string ContentType { get; set; }
        public long FileSize { get; set; }
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;

    }
}
