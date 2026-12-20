using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace TaskManagerAI
{
    public class GeminiAiService : IAiService
    {
        private const string Model = "gemini-3.8-flash";
        private static readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(120) };

        public async Task<List<string>> AltGorevUretAsync(string baslik, string aciklama)
        {
            var anahtar = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (string.IsNullOrWhiteSpace(anahtar))
                throw new InvalidOperationException(
                    "GEMINI_API_KEY ortam değişkeni bulunamadı. Visual Studio'yu yeniden başlatmayı deneyin.");

            var istem = $"Şu görevi 4 ile 6 arasında somut alt göreve böl. " +
                        $"Görev: {baslik}. Açıklama: {aciklama}. " +
                        "Yalnızca alt görev başlıklarını, her satıra bir tane olacak şekilde, " +
                        "numara veya işaret kullanmadan Türkçe yaz.";

            var govde = JsonSerializer.Serialize(new
            {
                contents = new[] { new { parts = new[] { new { text = istem } } } }
            });

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{Model}:generateContent";
            HttpResponseMessage yanit = null!;
            string metin = "";
            for (int deneme = 1; deneme <= 4; deneme++)
            {
                using var istek = new HttpRequestMessage(HttpMethod.Post, url)
                {
                    Content = new StringContent(govde, Encoding.UTF8, "application/json")
                };
                istek.Headers.Add("x-goog-api-key", anahtar);

                try
                {
                    yanit = await _http.SendAsync(istek);
                }
                catch (TaskCanceledException) when (deneme < 4)
                {
                    await Task.Delay(2000 * deneme);
                    continue;
                }
                metin = await yanit.Content.ReadAsStringAsync();

                int kod = (int)yanit.StatusCode;
                if (yanit.IsSuccessStatusCode || (kod != 503 && kod != 429)) break;
                await Task.Delay(2000 * deneme); // 2, 4, 6 saniye bekle
            }

            if (!yanit.IsSuccessStatusCode)
                throw new HttpRequestException($"Yapay zeka servisi hata döndürdü ({(int)yanit.StatusCode}): {metin}");

            using var doc = JsonDocument.Parse(metin);
            var cevap = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? "";

            return cevap
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => s.TrimStart('-', '*', '•', ' ', '1', '2', '3', '4', '5', '6', '7', '8', '9', '.', ')'))
                .Where(s => s.Length > 0)
                .ToList();
        }
    }
}
