namespace AmalEPeyhum;

/// <summary>What is typed in a form, by field name.</summary>
public sealed class FormValues
{
    private readonly Dictionary<string, string> values = [];

    public string this[string name]
    {
        get => values.GetValueOrDefault(name, "");
        set => values[name] = value ?? "";
    }

    public DateOnly? Date(string name) => DateOnly.TryParseExact(this[name], "yyyy-MM-dd", out var date) ? date : null;
    public void Date(string name, DateOnly? date) => this[name] = date?.ToString("yyyy-MM-dd") ?? "";

    /// <summary>An empty field is null. Something that is not a number is false.</summary>
    public bool Number(string name, out decimal? number)
    {
        number = null;
        var text = this[name].Trim().Replace(",", "").Replace("$", "").TrimEnd('%');
        if (text == "") return true;
        if (!decimal.TryParse(text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var parsed) || Math.Abs(parsed) > 100_000_000) return false;
        number = parsed;
        return true;
    }
}
