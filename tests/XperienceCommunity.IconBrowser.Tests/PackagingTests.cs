using System.Reflection;
using System.Text.RegularExpressions;
using Kentico.Xperience.Admin.Base;
using Microsoft.Extensions.FileProviders;
using XperienceCommunity.IconBrowser.Admin;

namespace XperienceCommunity.IconBrowser.Tests;

public class PackagingTests
{
    private static readonly Assembly Package = typeof(IconBrowserApplication).Assembly;

    // Where Kentico looks for the script of the client module registered as ("xperiencecommunity", "icon-browser"),
    // and the name it accepts. With two matching files it refuses to start.
    private static string ReadClientScript()
    {
        var files = new ManifestEmbeddedFileProvider(Package)
            .GetDirectoryContents("adminresources/xperiencecommunity.icon.browser")
            .Where(x => Regex.IsMatch(x.Name, @"^entry([.]kxh[.]\w+)?[.]js$"))
            .ToList();

        using (var reader = new StreamReader(Assert.Single(files).CreateReadStream()))
        {
            return reader.ReadToEnd();
        }
    }

    [Fact]
    public void Embeds_the_client_script_where_Kentico_looks_for_it()
    {
        Assert.Contains("@kentico/xperience-admin-base", ReadClientScript());
    }

    [Fact]
    public void Has_a_component_in_the_script_for_every_page()
    {
        var script = ReadClientScript();

        // The application itself is a page too, with a template of Kentico's.
        var components = Package.GetCustomAttributes<UIPageAttribute>()
            .Select(x => x.TemplateName)
            .Where(x => x.StartsWith("@xperiencecommunity/icon-browser/"))
            .Select(x => x.Split('/').Last() + "Template")
            .ToList();

        Assert.Equal(2, components.Count);
        Assert.All(components, x => Assert.Contains(x, script));
    }
}
