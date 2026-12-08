namespace Optimizer.Core;

/// <summary>A catalog entry with an English and a German text (service notes, features, apps, removable apps).</summary>
public interface IBilingual
{
    string En { get; }
    string De { get; }
}

/// <summary>The one rule for catalog texts in multiple languages: German when running in German, Chinese from ZhCatalog when running in Chinese, else English.</summary>
public static class Bilingual
{
    public static string Pick(string lang, string en, string de) => lang switch
    {
        "de" when de.Length > 0 => de,
        "zh" => ZhCatalog.Text(en),
        _ => en,
    };

    public static string Text(this IBilingual entry, string lang) => Pick(lang, entry.En, entry.De);
}
