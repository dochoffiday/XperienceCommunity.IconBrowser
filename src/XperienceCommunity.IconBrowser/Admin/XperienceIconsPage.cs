using CMS.Core;
using Kentico.Xperience.Admin.Base;
using Microsoft.Extensions.Options;
using XperienceCommunity.IconBrowser;
using XperienceCommunity.IconBrowser.Admin;

[assembly: UIPage(
    parentType: typeof(IconBrowserApplication),
    slug: "xperience-icons",
    uiPageType: typeof(XperienceIconsPage),
    name: "Xperience Icons",
    templateName: "@xperiencecommunity/icon-browser/XperienceIcons",
    order: UIPageOrder.First)]

namespace XperienceCommunity.IconBrowser.Admin;

/// <summary>
/// Lists the xp- icons of the administration itself. Their names are known to the client script.
/// </summary>
public sealed class XperienceIconsPage(
    IServiceProvider services,
    IOptions<IconBrowserOptions> options,
    IAppSettingsService appSettingsService,
    IEventLogService eventLogService)
    : IconSearchPage<IconPageClientProperties>(
        services,
        options,
        appSettingsService,
        eventLogService)
{
}
