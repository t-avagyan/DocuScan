using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Constraints;
using System.Net.NetworkInformation;

namespace DocuScan.API.Controllers
{
    [ApiController]
    [Route("api/documents")]
    public class DocumentController(IWebHostEnvironment environment) : ControllerBase
    {
        private static string[] allowedExtensions = [".pdf", ".jpg", ".jpeg", ".png"];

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

            await using var fileStream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(fileStream);

            return Ok(new { Id = fileName, file.FileName });
        }
    }
}
