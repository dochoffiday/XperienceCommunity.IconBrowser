using Microsoft.Extensions.DependencyInjection;

namespace XperienceCommunity.IconBrowser;

public static class IconBrowserServiceCollectionExtensions
{
    /// <summary>
    /// Changes the settings of the Icon Browser application. The application is there without this call.
    /// </summary>
    public static IServiceCollection AddIconBrowser(
        this IServiceCollection services,
        Action<IconBrowserOptions> configure)
    {
        return services.Configure(configure);
    }
}
