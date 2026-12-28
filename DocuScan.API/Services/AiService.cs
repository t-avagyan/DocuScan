namespace DocuScan.API.Services
{
    public class AiService(HttpClient client, IConfiguration configuration)
    {
        public async Task<string> AnalyzeAsync(string text)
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
                }
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent");
            request.Headers.Add("x-goog-api-key", configuration["Gemini:ApiKey"]);
            request.Content = JsonContent.Create(body);
            using var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
