using Kentico.Xperience.Admin.Base;
using Kentico.Xperience.Admin.Base.UIPages;
using XperienceCommunity.IconBrowser.Admin;

[assembly: UIApplication(
    identifier: IconBrowserApplication.IDENTIFIER,
    type: typeof(IconBrowserApplication),
    slug: "icon-browser",
    name: "Icon Browser",
    category: BaseApplicationCategories.DEVELOPMENT,
    icon: Icons.Palette,
    templateName: TemplateNames.SECTION_LAYOUT)]

namespace XperienceCommunity.IconBrowser.Admin;

public sealed class IconBrowserApplication : ApplicationPage
{
    /// <summary>
    /// What role permissions for the application are stored under.
    /// </summary>
    public const string IDENTIFIER = "XperienceCommunity.IconBrowser";
}
