using System.ClientModel;
using System.Diagnostics;
using CMS.Core;
using Kentico.Aira.Client;
using Kentico.Xperience.Admin.Base;
using Kentico.Xperience.Admin.Base.Internal;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using XperienceCommunity.IconBrowser.Icons;
using XperienceCommunity.IconBrowser.Search;

namespace XperienceCommunity.IconBrowser.Admin;

/// <summary>
/// What both tabs share: the widget icon font, and the optional AI search. The search calls AIRA's language model, so
/// every search uses AIRA credits. Kentico registers that model for its own use (the key is in a .Internal
/// namespace), so an update can break this without notice. What happens to each search is written to the event log
/// under "IconBrowser".
/// </summary>
public abstract class IconSearchPage<TClientProperties>(
    IServiceProvider services,
    IOptions<IconBrowserOptions> options,
    IAppSettingsService appSettingsService,
    IEventLogService eventLogService)
    : Page<TClientProperties>
    where TClientProperties : IconPageClientProperties, new()
{
    private const int INSUFFICIENT_CREDITS_STATUS = 402;
    private const string LOG_SOURCE = "IconBrowser";

    // Both tabs draw widget icons in their search results, so both need the font.
    public override Task<TClientProperties> ConfigureTemplateProperties(TClientProperties properties)
    {
        properties.AiSuggestionsEnabled = options.Value.EnableAiSuggestions;

        try
        {
            properties.Font = WidgetIconCatalog.LoadFont();
        }
        catch (Exception exception)
        {
            LogException("LOAD_FONT", exception);
        }

        return Task.FromResult(properties);
    }

    [PageCommand]
    public async Task<ICommandResponse<IconSearchResult>> SearchIcons(
        IconSearchArguments arguments,
        CancellationToken cancellationToken)
    {
        // The box is hidden when this is off, but the command can still be sent.
        if (!options.Value.EnableAiSuggestions)
        {
            return Failed("AI suggestions are turned off.");
        }

        var description = arguments?.Description?.Trim();

        if (string.IsNullOrEmpty(description))
        {
            return Failed("Describe what the icon is for.");
        }

        try
        {
            var isEnabled = !bool.TryParse(appSettingsService["CMSEnableAira"], out var setting) || setting;
            var airaClient = services.GetService<IAiraClient>();

            if (!isEnabled || airaClient == null || !await airaClient.IsAvailable(cancellationToken))
            {
                eventLogService.LogWarning(
                    LOG_SOURCE,
                    "AIRA_UNAVAILABLE",
                    isEnabled
                        ? "AIRA was not called: it is not available for this site."
                        : "AIRA was not called: CMSEnableAira is false.");

                return Failed("AIRA isn't available on this site. Check that it is enabled and licensed.");
            }

            var stopwatch = Stopwatch.StartNew();

            var result = await IconSearch.Find(
                services.GetRequiredKeyedService<IChatClient>(AiraChatClientLlmProfileKeys.GENERAL_PURPOSE),
                description,
                arguments!.XperienceIcons,
                WidgetIconCatalog.LoadIcons(),
                options.Value.SiteDescription,
                response => eventLogService.LogInformation(
                    LOG_SOURCE,
                    "AIRA_REPLY",
                    $"Asked about: {description}\nAIRA replied after {stopwatch.Elapsed.TotalSeconds:0.0} s. Tokens in: {response.Usage?.InputTokenCount}, out: {response.Usage?.OutputTokenCount}.\n{response.Text}"),
                cancellationToken);

            return ResponseFrom(result);
        }
        catch (ClientResultException exception) when (exception.Status == INSUFFICIENT_CREDITS_STATUS)
        {
            eventLogService.LogWarning(
                LOG_SOURCE,
                "NO_CREDITS",
                "AIRA refused the search: not enough credits.");

            return Failed("There aren't enough AIRA credits for this search.");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            LogException("SEARCH_ICONS", exception);

            return Failed("The search failed. The event log has the details.");
        }
    }

    protected void LogException(
        string eventCode,
        Exception exception)
    {
        eventLogService.LogException(
            LOG_SOURCE,
            eventCode,
            exception);
    }

    private ICommandResponse<IconSearchResult> Failed(string message)
    {
        return ResponseFrom(new IconSearchResult { ErrorMessage = message });
    }
}

public class IconPageClientProperties : TemplateClientProperties
{
    /// <summary>
    /// The widget icon font as base64.
    /// </summary>
    public string? Font { get; set; }

    public bool AiSuggestionsEnabled { get; set; }
}
