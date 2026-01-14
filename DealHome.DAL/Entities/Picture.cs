namespace DealHome.DAL.Entities
{
    public class Picture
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
        public string BlobUrl { get; set; }
    }
}