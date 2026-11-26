using System.Text;
using System.Text.RegularExpressions;

namespace DotNetHistory.Services;

public class GitHubAiService : IAiAssistantService
{
    private readonly HttpClient _httpClient;

    public GitHubAiService()
    {
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(60)
        };
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("DotNetHistoryApp/1.0");
    }

    public async Task<string> AskAboutFeatureAsync(
        string featureName,
        string description,
        string currentCode,
        string? consoleOutput,
        string userPrompt,
        string modelName = "openai-fast")
    {
        try
        {
            var promptBuilder = new StringBuilder();
            promptBuilder.AppendLine("Ты эксперт по C# и .NET. Отвечай кратко и технически точно на русском языке.");
            promptBuilder.AppendLine($"Фича C# .NET: {featureName}");

            if (!string.IsNullOrWhiteSpace(description))
            {
                promptBuilder.AppendLine($"Описание: {description}");
            }

            if (!string.IsNullOrWhiteSpace(currentCode))
            {
                var safeCode = currentCode.Length > 1000 ? currentCode[..1000] + "\n// ..." : currentCode;
                promptBuilder.AppendLine($"Код:\n{safeCode}");
            }

            if (!string.IsNullOrWhiteSpace(consoleOutput))
            {
                var safeOutput = consoleOutput.Length > 400 ? consoleOutput[..400] + "..." : consoleOutput;
                promptBuilder.AppendLine($"Вывод консоли:\n{safeOutput}");
            }

            promptBuilder.AppendLine($"Вопрос: {userPrompt}");

            var fullPrompt = promptBuilder.ToString();
            if (fullPrompt.Length > 2000)
            {
                fullPrompt = fullPrompt[..2000];
            }
     
            var encodedPrompt = Uri.EscapeDataString(fullPrompt);
            var url = $"https://text.pollinations.ai/{encodedPrompt}?model=openai-fast";

            using var response = await _httpClient.GetAsync(url);
            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return $"[Ошибка {(int)response.StatusCode}]: {responseText}";
            }

            var cleanAnswer = Regex.Replace(responseText, @"<think>[\s\S]*?</think>", string.Empty).Trim();

            return string.IsNullOrWhiteSpace(cleanAnswer)
                ? "Модель вернула пустой ответ."
                : $"[Модель: openai-fast]\n\n{cleanAnswer}";
        }
        catch (TaskCanceledException)
        {
            return "[Ошибка]: Превышено время ожидания ответа (60 сек). Попробуйте ещё раз.";
        }
        catch (Exception ex)
        {
            return $"[Ошибка]: {ex.Message}";
        }
    }
}
