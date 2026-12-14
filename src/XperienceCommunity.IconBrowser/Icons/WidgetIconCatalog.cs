using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace XperienceCommunity.IconBrowser.Icons;

/// <summary>
/// The icon- classes that widgets, sections and form components can use as their IconClass.
/// Kentico has no API for them, so they are read out of its Page Builder assembly: the class names from the
/// Form Builder stylesheet, and the font that draws them. Both resource names are Kentico internals and could
/// change in an update.
/// </summary>
internal static class WidgetIconCatalog
{
    private const string ASSEMBLY_NAME = "Kentico.Content.Web.Rcl";
    private const string RESOURCE_PREFIX = "Kentico.Content.Web.Rcl.resources.Kentico.Scripts.builders.";
    private const string STYLESHEET = RESOURCE_PREFIX + "form-builder.css";
    private const string FONT = RESOURCE_PREFIX + "Core-icons.woff";

    // Our own copy of Kentico's published descriptions, embedded in this assembly.
    private const string DESCRIPTIONS = "XperienceCommunity.IconBrowser.WidgetIconDescriptions.txt";

    private static readonly Regex Comments = new(@"/\*.*?\*/", RegexOptions.Singleline);

    // A CSS rule whose content is a single escaped character, such as .a:before,.b:before{content:"\e695"}.
    // Other declarations may come before the content.
    private static readonly Regex GlyphRules = new(@"(?<selectors>[^{};]+)\{(?:[^{}]*;)?\s*content\s*:\s*[""']\\(?<code>[0-9a-fA-F]+)[""']");

    // Only the icon's own selector: a rule with a parent selector (right-to-left variants and the like) is skipped.
    private static readonly Regex IconSelector = new(@"^\.(?<name>icon-[a-z0-9-]+)::?before$");

    public static List<WidgetIcon> LoadIcons()
    {
        var icons = ParseIcons(Encoding.UTF8.GetString(ReadResource(STYLESHEET)));

        if (icons.Count == 0)
        {
            throw new InvalidOperationException($"No icon- rules were found in '{STYLESHEET}'.");
        }

        return icons;
    }

    // What each icon looks like, by name. Icons Kentico adds later have no entry until the file is updated.
    public static Dictionary<string, string> LoadDescriptions()
    {
        using (var stream = typeof(WidgetIconCatalog).Assembly.GetManifestResourceStream(DESCRIPTIONS))
        {
            if (stream == null)
            {
                throw new InvalidOperationException($"'{DESCRIPTIONS}' is missing from the assembly.");
            }

            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                return reader.ReadToEnd()
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Where(x => !x.StartsWith('#'))
                    .Select(x => x.Split('\t', 2))
                    .ToDictionary(x => x[0], x => x[1], StringComparer.Ordinal);
            }
        }
    }

    // The icon font as base64, ready to send to the browser.
    public static string LoadFont()
    {
        return Convert.ToBase64String(ReadResource(FONT));
    }

    private static byte[] ReadResource(string name)
    {
        var assembly = Assembly.Load(ASSEMBLY_NAME);

        using (var stream = assembly.GetManifestResourceStream(name))
        {
            if (stream == null)
            {
                throw new InvalidOperationException($"'{ASSEMBLY_NAME}' has no resource '{name}'.");
            }

            using (var memory = new MemoryStream())
            {
                stream.CopyTo(memory);

                return memory.ToArray();
            }
        }
    }

    // One entry per picture. The stylesheet gives each picture's current name first and its older names
    // (icon-app-, icon-w- and so on) after it, so the first name is the one shown.
    private static List<WidgetIcon> ParseIcons(string css)
    {
        var iconsByGlyph = new Dictionary<string, WidgetIcon>(StringComparer.Ordinal);
        var names = new HashSet<string>(StringComparer.Ordinal);

        foreach (Match rule in GlyphRules.Matches(Comments.Replace(css, string.Empty)))
        {
            var glyph = char.ConvertFromUtf32(Convert.ToInt32(rule.Groups["code"].Value, 16));

            foreach (var selector in rule.Groups["selectors"].Value.Split(','))
            {
                var match = IconSelector.Match(selector.Trim());

                if (!match.Success || !names.Add(match.Groups["name"].Value))
                {
                    continue;
                }

                var name = match.Groups["name"].Value;

                if (iconsByGlyph.TryGetValue(glyph, out var icon))
                {
                    icon.Aliases.Add(name);
                }
                else
                {
                    iconsByGlyph.Add(glyph, new WidgetIcon { Name = name, Glyph = glyph });
                }
            }
        }

        return iconsByGlyph.Values
            .OrderBy(x => x.Name, StringComparer.Ordinal)
            .ToList();
    }
}
