using XperienceCommunity.IconBrowser.Icons;

namespace XperienceCommunity.IconBrowser.Search;

public sealed class IconSearchArguments
{
    public string? Description { get; set; }

    /// <summary>
    /// The names of the xp- icons, sent by the browser because that is where Kentico's icon set lives.
    /// </summary>
    public List<string>? XperienceIcons { get; set; }
}

public sealed class IconSearchResult
{
    public List<string> XperienceIcons { get; set; } = [];

    public List<WidgetIcon> WidgetIcons { get; set; } = [];

    public string? ErrorMessage { get; set; }
}
