namespace FluxBrowser.Browser;

internal readonly record struct TabStripLayout(double Regular, double Selected, double Pinned, double Limit)
{
    public const double AddWidth = 34;

    public static TabStripLayout Measure(double width, int pinned, int regular, bool selectedRegular, double? locked)
    {
        const double max = 240, compact = 18;
        double limit = Math.Max(0, width - AddWidth - 16);
        int others = regular - (selectedRegular ? 1 : 0);
        double selected = selectedRegular ? Math.Min(76, limit) : 0;
        double pin = pinned == 0 ? 0 : Math.Clamp((limit - selected - others * compact) / pinned, compact, 40);
        double available = limit - pinned * pin;
        double ceiling = locked is { } previous ? Math.Clamp(previous, compact, max) : max;
        double ideal = regular == 0 ? 0 : Math.Clamp((available - 48) / regular, compact, ceiling);
        selected = Math.Max(selected, ideal);
        double room = others > 0 ? (available - (selectedRegular ? selected : 0)) / others : ideal;
        double normal = Math.Clamp((available - 48 - (selectedRegular ? selected : 0)) / Math.Max(1, others), 26, max);
        return new(Math.Clamp(Math.Min(normal, room), compact, ceiling), selected, pin, limit);
    }
}
