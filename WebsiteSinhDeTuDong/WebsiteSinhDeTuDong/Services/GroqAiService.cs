using System.Text;
using System.Text.Json;
using WebsiteSinhDeTuDong.Controllers;

namespace WebsiteSinhDeTuDong.Services
{
    public class GroqAiService : IGroqAiService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public GroqAiService(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
        }

        public async Task<List<CauHoiAiDto>?> SinhCauHoiAsync(string textContent, int soCau)
        {
            var apiKey = _configuration["GroqApi:ApiKey"];
            var url = _configuration["GroqApi:Url"];
            var model = _configuration["GroqApi:Model"];

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new Exception("Chưa cấu hình Groq API Key.");

            if (string.IsNullOrWhiteSpace(url))
                throw new Exception("Chưa cấu hình Groq API Url.");

            if (string.IsNullOrWhiteSpace(model))
                throw new Exception("Chưa cấu hình Groq API Model.");

            apiKey = apiKey.Trim();
            url = url.Trim();
            model = model.Trim();

            if (textContent.Length > 6000)
                textContent = textContent.Substring(0, 6000);

            var prompt = $@"Dựa vào nội dung sau, hãy tạo ra {soCau} câu hỏi trắc nghiệm bằng tiếng Việt.
Mỗi câu hỏi phải có 4 đáp án A, B, C, D và chỉ có 1 đáp án đúng.
Phân loại độ khó: ""de"", ""trungbinh"", hoặc ""kho"".

Trả về JSON theo định dạng sau, chỉ JSON thuần:
[
  {{
    ""noiDung"": ""Câu hỏi"",
    ""dapAnA"": ""Đáp án A"",
    ""dapAnB"": ""Đáp án B"",
    ""dapAnC"": ""Đáp án C"",
    ""dapAnD"": ""Đáp án D"",
    ""dapAnDung"": ""A"",
    ""mucDo"": ""de"",
    ""giaiThich"": ""Giải thích ngắn""
  }}
]

Nội dung tài liệu:
{textContent}";

            _httpClient.Timeout = TimeSpan.FromSeconds(60);

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Bearer {apiKey}");

            var requestBody = new
            {
                model = model,
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = "Bạn là chuyên gia tạo câu hỏi trắc nghiệm. Chỉ trả về JSON thuần, không giải thích thêm."
                    },
                    new
                    {
                        role = "user",
                        content = prompt
                    }
                },
                temperature = 0.7,
                max_tokens = 4096
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Lỗi Groq API: " + responseText);
            }

            using var doc = JsonDocument.Parse(responseText);

            var text = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";

            text = text.Trim();

            if (text.StartsWith("```json"))
                text = text.Substring(7);

            if (text.StartsWith("```"))
                text = text.Substring(3);

            if (text.EndsWith("```"))
                text = text.Substring(0, text.Length - 3);

            text = text.Trim();

            try
            {
                return JsonSerializer.Deserialize<List<CauHoiAiDto>>(text,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
            }
            catch
            {
                throw new Exception("AI trả về dữ liệu không đúng định dạng JSON: " + text);
            }
        }
    }
}