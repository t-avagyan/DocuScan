using DocuScan.API.Enums;

namespace DocuScan.API.Entities
{
    public class Document
    {
        public Guid Id { get; set; }
        public string OriginalName { get; set; } = string.Empty;
        public string StoredName { get; set; } = string.Empty;
        public string? ExtractedText { get; set; }
        public float? OcrConfidence { get; set; }
        public string? Company {  get; set; }
        public string? InvoiceDate {  get; set; }
        public string? Total {  get; set; }
        public string? Summary {  get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public DocumentStatus Status { get; set; }
    }
}
