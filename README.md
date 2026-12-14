# Icon Browser for Xperience by Kentico

Every admin and widget icon, on one screen. Click one to copy its name.

## Install

```
dotnet add package XperienceCommunity.IconBrowser
```

Open **Development → Icon Browser** in the admin. That's it.

Needs Xperience by Kentico 31.7.4 or later.

| Tab | Icons | Use them in |
|---|---|---|
| Xperience Icons | `xp-` | `UIApplication`, `UICategory` and other admin registrations |
| Widget Icons | `icon-` | `IconClass` of widgets, sections and form components |

## Ask AIRA (optional)

Describe what you need, such as "a list of upcoming events", and get five suggestions of each kind.

```csharp
using XperienceCommunity.IconBrowser;

builder.Services.AddIconBrowser(options =>
{
    options.EnableAiSuggestions = true;
    options.SiteDescription = "an online shop for garden tools"; // optional, for better picks
});
```

Rather use configuration?

```csharp
builder.Services.Configure<IconBrowserOptions>(builder.Configuration.GetSection("IconBrowser"));
```

Before you turn it on:

- **It costs AIRA credits.** Roughly 14,000 tokens a search.
- **Kentico doesn't support it.** It calls AIRA's language model directly, so any update can break it.
- **It sends** what you type, `SiteDescription` and the icon lists. Nothing else.

Each search is logged in the event log under `IconBrowser`.

## If something looks off after an upgrade

Kentico has no API for widget icons, so they are read from inside its own assembly. The descriptions AIRA gets are a
copy of [Kentico's list](https://github.com/Kentico/xperience-by-kentico-component-icons), so newer icons have none.

## Contributing

You need Node 22, the .NET SDK 9.0.200 or newer and the .NET 8 runtime. Build the admin client first:

```
cd src/XperienceCommunity.IconBrowser/Client
npm ci
npm run build
cd ../../..
dotnet test XperienceCommunity.IconBrowser.slnx
```

To release, push a tag such as `v0.1.0`. One-time setup is described at the top of
[publish.yml](https://github.com/dochoffiday/XperienceCommunity.IconBrowser/blob/main/.github/workflows/publish.yml).

## License

[MIT](https://github.com/dochoffiday/XperienceCommunity.IconBrowser/blob/main/LICENSE). The widget icon descriptions
are Kentico's, also MIT
([notice](https://github.com/dochoffiday/XperienceCommunity.IconBrowser/blob/main/src/XperienceCommunity.IconBrowser/Icons/WidgetIconDescriptions.txt)).
