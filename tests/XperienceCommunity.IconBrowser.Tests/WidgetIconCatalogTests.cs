using XperienceCommunity.IconBrowser.Icons;

namespace XperienceCommunity.IconBrowser.Tests;

// These read the real resources of the Kentico version the package is built against, so an update that moves or
// reshapes them fails here.
public class WidgetIconCatalogTests
{
    [Fact]
    public void Reads_the_widget_icons_out_of_Kentico()
    {
        var icons = WidgetIconCatalog.LoadIcons();

        Assert.True(icons.Count > 300, $"Only {icons.Count} icons were found.");
        Assert.All(icons, x => Assert.StartsWith("icon-", x.Name));
        Assert.All(icons, x => Assert.NotEmpty(x.Glyph));
        Assert.Equal(icons.Count, icons.Select(x => x.Glyph).Distinct().Count());
        Assert.Contains(icons, x => x.Aliases.Count > 0);
    }

    [Fact]
    public void Reads_the_icon_font_out_of_Kentico()
    {
        var font = Convert.FromBase64String(WidgetIconCatalog.LoadFont());

        Assert.Equal("wOFF", System.Text.Encoding.ASCII.GetString(font, 0, 4));
    }

    [Fact]
    public void Has_a_description_for_nearly_every_icon()
    {
        var descriptions = WidgetIconCatalog.LoadDescriptions();
        var icons = WidgetIconCatalog.LoadIcons();

        var described = icons.Count(icon => icon.Aliases.Prepend(icon.Name).Any(descriptions.ContainsKey));

        Assert.True(described >= icons.Count * 0.95, $"Only {described} of {icons.Count} icons have a description.");
    }
}
