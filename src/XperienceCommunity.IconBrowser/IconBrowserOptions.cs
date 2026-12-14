namespace XperienceCommunity.IconBrowser;

/// <summary>
/// The settings of the Icon Browser application. All are optional: without any, the application lists and filters the
/// icons and makes no AI calls.
/// </summary>
public sealed class IconBrowserOptions
{
    /// <summary>
    /// Adds a box that asks AIRA which icons suit a description. Every search uses AIRA credits, and it calls a model
    /// Kentico registers for its own use, so a Kentico update can break it. Off by default.
    /// </summary>
    public bool EnableAiSuggestions { get; set; }

    /// <summary>
    /// A few words about the website, such as "an online shop for garden tools", sent with each search so the model
    /// reads a description in that light.
    /// </summary>
    public string? SiteDescription { get; set; }
}
