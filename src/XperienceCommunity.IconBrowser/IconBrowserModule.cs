using CMS;
using Kentico.Xperience.Admin.Base;
using XperienceCommunity.IconBrowser;

[assembly: AssemblyDiscoverable]
[assembly: RegisterModule(typeof(IconBrowserModule))]

namespace XperienceCommunity.IconBrowser;

internal sealed class IconBrowserModule : AdminModule
{
    public IconBrowserModule()
        : base("XperienceCommunity.IconBrowser")
    {
    }

    protected override void OnInit()
    {
        base.OnInit();

        // Has to match AdminOrgName and ProjectName in the project file, and the webpack configuration.
        RegisterClientModule("xperiencecommunity", "icon-browser");
    }
}
