using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace TaskManagerAI
{
    public class GeminiAiService : IAiService
    {
        private static readonly string[] GeminiModelleri =
        [
            "gemini-3.8-flash",
            "gemini-2.5-flash"
        ];

        private static readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(120) };
        private readonly string _ollamaUrl;

        public GeminiAiService(string ollamaUrl = "http://localhost:11434")
        {
            _ollamaUrl = ollamaUrl.TrimEnd('/');
        }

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

            string? sonHata = null;

            foreach (var model in GeminiModelleri)
            {
                var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";

                for (int deneme = 1; deneme <= 3; deneme++)
                {
                    try
                    {
                        using var istek = new HttpRequestMessage(HttpMethod.Post, url)
                        {
                            Content = new StringContent(govde, Encoding.UTF8, "application/json")
                        };
                        istek.Headers.Add("x-goog-api-key", anahtar);

                        using var zaman = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                        using var yanit = await _http.SendAsync(istek, zaman.Token);
                        var metin = await yanit.Content.ReadAsStringAsync(zaman.Token);

                        if (yanit.IsSuccessStatusCode)
                            return SatirlaraAyir(GeminiMetniniOku(metin));

                        int kod = (int)yanit.StatusCode;
                        sonHata = $"({kod}) {metin}";

                        // 503/429/502/504 ise aynı modelde tekrar dene, değilse sonraki modele geç
                        if (kod is not (503 or 429 or 502 or 504))
                            break;
                    }
                    catch (TaskCanceledException ex)
                    {
                        sonHata = $"Zaman aşımı: {ex.Message}";
                    }
                    catch (HttpRequestException ex)
                    {
                        sonHata = $"Ağ hatası: {ex.Message}";
                    }

                    if (deneme < 3)
                    {
                        int jitter = Random.Shared.Next(300, 900);
                        await Task.Delay(1500 * deneme + jitter);
                    }
                }
            }

            // Gemini tüm denemelerde düşerse yerel Ollama yedeğine geç
            try
            {
                var ollamaMetin = await OllamaCagirAsync("gemma2:2b", istem);
                var liste = SatirlaraAyir(ollamaMetin);
                if (liste.Count > 0)
                    return liste;
            }
            catch (Exception ex)
            {
                sonHata = $"{sonHata} | Ollama fallback hatası: {ex.Message}";
            }

            throw new HttpRequestException($"Yapay zeka servisi hata döndürdü: {sonHata}");
        }

        private static string GeminiMetniniOku(string json)
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? "";
        }

        private async Task<string> OllamaCagirAsync(string model, string istem)
        {
            var govde = JsonSerializer.Serialize(new { model, prompt = istem, stream = false });
            using var istek = new HttpRequestMessage(HttpMethod.Post, $"{_ollamaUrl}/api/generate")
            {
                Content = new StringContent(govde, Encoding.UTF8, "application/json")
            };

            using var yanit = await _http.SendAsync(istek);
            yanit.EnsureSuccessStatusCode();

            var metin = await yanit.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(metin);
            return doc.RootElement.TryGetProperty("response", out var r)
                ? r.GetString() ?? ""
                : "";
        }

        private static List<string> SatirlaraAyir(string cevap)
        {
            return cevap
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => Regex.Replace(s, @"^[\s#\-\*\u2022\d\.\)\(:]+", ""))
                .Select(s => s.Replace("**", "").Replace("`", "").Trim())
                .Where(s => s.Length > 3 && !s.EndsWith(":"))
                .Take(8)
                .ToList();
        }
    }
}