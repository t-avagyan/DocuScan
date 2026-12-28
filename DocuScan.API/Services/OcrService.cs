using Tesseract;

namespace DocuScan.API.Services
{
    public class OcrService(IWebHostEnvironment environment)
    {
        public string ExtractText(string filePath, out float confidence)
        {
            var tessdataFolder = Path.Combine(environment.ContentRootPath, "TessData");
            using var tesseract = new TesseractEngine(tessdataFolder, "eng", EngineMode.Default);
            using var image = Pix.LoadFromFile(filePath);
            using var page = tesseract.Process(image);

            confidence = page.GetMeanConfidence();

            return page.GetText();
        }
    }
}
