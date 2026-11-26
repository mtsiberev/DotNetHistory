namespace DotNetHistory.Services;

public interface IAiAssistantService
{
    Task<string> AskAboutFeatureAsync(
        string featureName,
        string description,
        string currentCode,
        string? consoleOutput,
        string userPrompt,
        string modelName = "openai-large");
}
