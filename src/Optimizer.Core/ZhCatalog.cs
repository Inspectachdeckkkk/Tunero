using System.Text.Json;

namespace Optimizer.Core;

/// <summary>Simplified Chinese translations of catalog texts (Catalog/I18n/zh.json).</summary>
public static class ZhCatalog
{
    private static readonly Lazy<IReadOnlyDictionary<string, string>> Map = new(Load);

    public static string Text(string en) =>
        en.Length > 0 && Map.Value.TryGetValue(en, out var zh) && zh.Length > 0 ? zh : en;

    private static IReadOnlyDictionary<string, string> Load()
    {
        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, string>>(Catalog.CatalogData.ReadResourceText("Catalog.I18n.zh.json"))
                   ?? new Dictionary<string, string>();
        }
        catch (FileNotFoundException)
        {
            return new Dictionary<string, string>();
        }
    }
}
