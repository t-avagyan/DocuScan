using DocuScan.API.Models;
using System.Text.Json;

namespace DocuScan.API.Services
{
    public class AiService(HttpClient client, IConfiguration configuration)
    {
        public async Task<InvoiceData?> AnalyzeAsync(string text)
        {
            var prompt = $"from this document give me company, date, total, summary fields, and answer only in JSON : {text}";
            var body = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                },
                generationConfig = new {responseMimeType = "application/json"}
            };

            

            using var request = new HttpRequestMessage(HttpMethod.Post, "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent");
            request.Headers.Add("x-goog-api-key", configuration["Gemini:ApiKey"]);
            request.Content = JsonContent.Create(body);
            using var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            using var json = JsonDocument.Parse(content);

            var candidates = json.RootElement.GetProperty("candidates")[0];
            var textContent = candidates.GetProperty("content");
            var parts = textContent.GetProperty("parts")[0];
            var textResult = parts.GetProperty("text");
            var result = textResult.GetString();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<InvoiceData>(result!, options);
        }
    }
}
