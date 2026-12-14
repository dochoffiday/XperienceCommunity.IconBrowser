using CMS.Core;
using Kentico.Xperience.Admin.Base;
using Microsoft.Extensions.Options;
using XperienceCommunity.IconBrowser;
using XperienceCommunity.IconBrowser.Admin;
using XperienceCommunity.IconBrowser.Icons;

[assembly: UIPage(
    parentType: typeof(IconBrowserApplication),
    slug: "widget-icons",
    uiPageType: typeof(WidgetIconsPage),
    name: "Widget Icons",
    templateName: "@xperiencecommunity/icon-browser/WidgetIcons",
    order: 200)]

namespace XperienceCommunity.IconBrowser.Admin;

/// <summary>
/// Lists the icon- classes that widgets, sections and form components can use as their IconClass.
/// </summary>
public sealed class WidgetIconsPage(
    IServiceProvider services,
    IOptions<IconBrowserOptions> options,
    IAppSettingsService appSettingsService,
    IEventLogService eventLogService)
    : IconSearchPage<WidgetIconsClientProperties>(
        services,
        options,
        appSettingsService,
        eventLogService)
{
    public override async Task<WidgetIconsClientProperties> ConfigureTemplateProperties(WidgetIconsClientProperties properties)
    {
        await base.ConfigureTemplateProperties(properties);

        try
        {
            properties.Icons = WidgetIconCatalog.LoadIcons();
        }
        catch (Exception exception)
        {
            LogException("LOAD_ICONS", exception);

            properties.Icons = [];
        }

        if (properties.Icons.Count == 0 || properties.Font == null)
        {
            properties.ErrorMessage = "The widget icons could not be read from Kentico's assembly. An update may have moved them. The event log has the details.";
        }

        return properties;
    }
}

public sealed class WidgetIconsClientProperties : IconPageClientProperties
{
    public List<WidgetIcon> Icons { get; set; } = [];

    public string? ErrorMessage { get; set; }
}
