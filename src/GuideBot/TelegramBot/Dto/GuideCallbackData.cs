namespace GuideBot.TelegramBot.Dto;

public static class GuideCallbackAction
{
    public const string ShowCategories = "categories";
    public const string ShowCategoryPlaces = "category_places";
    public const string ShowAttraction = "attraction";
    public const string ShowSearchPrompt = "search_prompt";
    public const string BackToMainMenu = "main_menu";
}

public class GuideCallbackData
{
    public string Action { get; }
    public string? Payload { get; }

    private GuideCallbackData(string action, string? payload)
    {
        Action = action;
        Payload = payload;
    }

    public static string Create(string action, string? payload = null)
    {
        return payload is null ? action : $"{action}|{payload}";
    }

    public static GuideCallbackData Parse(string input)
    {
        var parts = input.Split('|', 2, StringSplitOptions.TrimEntries);
        return new GuideCallbackData(parts[0], parts.Length > 1 ? parts[1] : null);
    }
}
