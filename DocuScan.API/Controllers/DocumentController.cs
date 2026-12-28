using DocuScan.API.Data;
using DocuScan.API.Entities;
using DocuScan.API.Models;
using DocuScan.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace DocuScan.API.Controllers
{
    [ApiController]
    [Route("api/document")]
    public class DocumentController(IWebHostEnvironment environment, AppDbContext context,
        OcrService service, AiService aiService) : ControllerBase
    {
        private static readonly string[] allowedExtensions = [".pdf", ".jpg", ".jpeg", ".png"];

        [HttpPost]
        public async Task<IActionResult> Create(IFormFile file)
        {
            if (file is null || file.Length == 0)
                return BadRequest("File is empty.");

            if (!allowedExtensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant()))
                return BadRequest("Not allwoed file type.");

            if (file.Length > 10 * 1024 * 1024)
                return BadRequest("File is too large.");

            var uploadFolder = Path.Combine(environment.ContentRootPath, "uploads");
            Directory.CreateDirectory(uploadFolder);
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadFolder, fileName);

            await using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            var document = new Document
            {
                Id = Guid.NewGuid(),
                OriginalName = Path.GetFileName(file.FileName),
                StoredName = fileName,
                Status = Enums.DocumentStatus.Uploaded
            };

           InvoiceData? result = null;

            if(Path.GetExtension(fileName).ToLowerInvariant() is not ".pdf")
            {
                document.ExtractedText = service.ExtractText(filePath, out var confidence);
                document.OcrConfidence = confidence;
                document.Status = Enums.DocumentStatus.Processed;

                result = await aiService.AnalyzeAsync(document.ExtractedText);

                document.Company = result?.Company;
                document.InvoiceDate = result?.Date;
                document.Total = result?.Total;
                document.Summary = result?.Summary;
            }

            await context.Documents.AddAsync(document);
            await context.SaveChangesAsync();

            return Ok(new { document.Id, document.OriginalName, document.ExtractedText, document.OcrConfidence, result}); 
        }
    }
}
