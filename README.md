# XperienceCommunity.IconBrowser

An administration application for Xperience by Kentico that shows every icon the platform has, so you can find one and
copy its name.

## Install

Add the package to the project of your Xperience application:

```
dotnet add package XperienceCommunity.IconBrowser
```

That is all. An **Icon Browser** application appears in the administration under **Development**. It needs
Xperience by Kentico 31.7.4 or later, the version it is built and tested against.

## What you get

| Tab | Icons | Where the names are used |
|---|---|---|
| Xperience Icons | The `xp-` icons of the administration | `UIApplication`, `UICategory` and other admin registrations |
| Widget Icons | The `icon-` icons | The `IconClass` of widgets, sections and form components |

Type in the filter box to narrow a list down (older names of a widget icon are found too), and click an icon to copy
its name.

## Icon suggestions with AIRA

Optionally, a second box takes a description such as "a list of upcoming events" and suggests five icons of each
kind. It is off by default.

```csharp
using XperienceCommunity.IconBrowser;

builder.Services.AddIconBrowser(options =>
{
    options.EnableAiSuggestions = true;
    options.SiteDescription = "an online shop for garden tools";
});
```

The settings can also come from configuration, under any section name you like:

```csharp
builder.Services.Configure<IconBrowserOptions>(builder.Configuration.GetSection("IconBrowser"));
```

| Setting | Default | What it does |
|---|---|---|
| `EnableAiSuggestions` | `false` | Shows the box and lets it call AIRA. |
| `SiteDescription` | none | A few words about your website, sent with each search so descriptions are read in that light. |

Before turning it on:

- **It uses AIRA credits.** AIRA has to be available for your site. Each search sends the names of all the icons and
  what the widget icons look like, roughly 14,000 tokens.
- **It is not a supported API.** The package calls the language model Kentico registers for its own features. Kentico
  does not offer it to custom code and can change it in any update.
- **What is sent:** the description you type, `SiteDescription`, and the icon lists. Nothing else about your site.

Each search is written to the event log under `IconBrowser`, with the description, the reply and the token counts.

## Decisions worth knowing

- Kentico has no API for the widget icons, so their names and font are read from resources inside its
  `Kentico.Content.Web.Rcl` assembly. An update can move them; the tab then says so and the event log has the reason.
- The descriptions of the widget icons are copied from
  [Kentico.Xperience.ComponentIcons](https://github.com/Kentico/xperience-by-kentico-component-icons), which targets
  a newer .NET than this package and so can't be referenced. Icons added by later Kentico versions have none until the
  copy is updated.
- Only names that really exist are shown, whatever the model answers.

## Building from source

The admin client has to be built before the .NET projects, which embed it (Node 22):

```
cd src/XperienceCommunity.IconBrowser/Client
npm ci
npm run build
```

Then, from the root of the repository (the 9.0.200 SDK or newer, and the .NET 8 runtime):

```
dotnet test XperienceCommunity.IconBrowser.slnx
```

## Releases

Push a tag such as `v0.1.0`. [publish.yml](.github/workflows/publish.yml) tests, packs and pushes that version to
nuget.org; the one-time setup is described at the top of that file.

## License

[MIT](LICENSE). The widget icon descriptions are Kentico's, also MIT; their notice is at the top of
[WidgetIconDescriptions.txt](src/XperienceCommunity.IconBrowser/Icons/WidgetIconDescriptions.txt).
