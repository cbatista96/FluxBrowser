namespace FluxBrowser.Browser;

internal static class PartialDownload
{
    /// <summary>
    /// A dead engine leaves whatever it had written under the final name, where it passes for a finished file. Renames it so nobody
    /// opens or installs half a download; nothing is deleted. Returns the new path, or null if there was nothing to set aside.
    /// </summary>
    public static string? SetAside(string path, long total)
    {
        var file = new FileInfo(path);
        if (!file.Exists || (total > 0 && file.Length >= total)) return null;
        string target = path + ".incompleto";
        for (int n = 1; File.Exists(target); n++) target = $"{path} ({n}).incompleto";
        file.MoveTo(target);
        return target;
    }
}
