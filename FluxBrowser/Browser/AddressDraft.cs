namespace FluxBrowser.Browser;

internal static class AddressDraft
{
    public static string? Capture(string displayedText, string pageAddress, string? typedBeforeSuggestion)
    {
        string text = typedBeforeSuggestion ?? displayedText;
        return text == pageAddress ? null : text;
    }
}
