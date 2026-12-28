using DocuScan.API.Enums;

namespace DocuScan.API.Entities
{
    public class Document
    {
        public Guid Id { get; set; }
        public string OriginalName { get; set; } = string.Empty;
        public string StoredName { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public DocumentStatus Status { get; set; }
    }
}
