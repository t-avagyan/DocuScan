using DocuScan.API.Data;
using DocuScan.API.Entities;
using DocuScan.API.Models;
using DocuScan.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocuScan.API.Controllers
{
    [ApiController]
    [Route("api/document")]
    public class DocumentController(IWebHostEnvironment environment, AppDbContext context,
        OcrService service, AiService aiService) : ControllerBase
    {
        private static readonly string[] allowedExtensions = [".jpg", ".jpeg", ".png"];

        [HttpPost]
        public async Task<IActionResult> Create(IFormFile file)
        {
            if (file is null || file.Length == 0)
                return BadRequest("File is empty.");

            if (!allowedExtensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant()))
                return BadRequest("Not allowed file type.");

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
                try
                {
                    document.ExtractedText = service.ExtractText(filePath, out var confidence);
                    document.OcrConfidence = confidence;

                    result = await aiService.AnalyzeAsync(document.ExtractedText);
                    
                    document.Status = Enums.DocumentStatus.Processed;
                }
                catch
                {
                    document.Status = Enums.DocumentStatus.Failed;
                }
                
                document.Company = result?.Company;
                document.InvoiceDate = result?.Date;
                document.Total = result?.Total;
                document.Summary = result?.Summary;
            }

            await context.Documents.AddAsync(document);
            await context.SaveChangesAsync();

            return Ok(new { document.Status, document.Id, document.OriginalName, document.ExtractedText, document.OcrConfidence, result}); 
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Document>> GetByIdAsync(Guid id)
        { 
            var result = await context.Documents.FirstOrDefaultAsync(d => d.Id == id);

            if (result is null)
                return NotFound($"Document with id {id} does not exist.");

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<List<Document>>> GetAllAsync()
        {
            var result = await context.Documents.ToListAsync();

            return Ok(result);
        }
    }
}
