namespace XperienceCommunity.IconBrowser.Icons;

public sealed class WidgetIcon
{
    /// <summary>
    /// The current class name, such as icon-heart.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// The character of the icon font that draws it.
    /// </summary>
    public required string Glyph { get; set; }

    /// <summary>
    /// Older class names of the same picture.
    /// </summary>
    public List<string> Aliases { get; set; } = [];
}
