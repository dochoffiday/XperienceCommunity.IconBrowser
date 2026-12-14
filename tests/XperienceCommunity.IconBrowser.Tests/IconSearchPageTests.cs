using XperienceCommunity.IconBrowser.Admin;
using XperienceCommunity.IconBrowser.Search;

namespace XperienceCommunity.IconBrowser.Tests;

public class IconSearchPageTests
{
    private readonly PageServices services = new();

    private XperienceIconsPage XperiencePage()
    {
        return services.Create((provider, options, settings, eventLog) => new XperienceIconsPage(
            provider,
            options,
            settings,
            eventLog));
    }

    private async Task<IconSearchResult> Search(string description = "A list of upcoming events")
    {
        var response = await XperiencePage().SearchIcons(
            new IconSearchArguments { Description = description, XperienceIcons = ["xp-heart"] },
            CancellationToken.None);

        return response.Result;
    }

    [Fact]
    public async Task Suggestions_are_off_by_default()
    {
        Assert.False(new IconBrowserOptions().EnableAiSuggestions);

        services.Options.EnableAiSuggestions = false;

        var properties = await XperiencePage().ConfigureTemplateProperties(new IconPageClientProperties());
        var result = await Search();

        Assert.False(properties.AiSuggestionsEnabled);
        Assert.Equal("AI suggestions are turned off.", result.ErrorMessage);
        Assert.Equal(0, services.Chat.Calls);
    }

    [Fact]
    public async Task Gives_the_widget_tab_its_icons_and_font()
    {
        var page = services.Create((provider, options, settings, eventLog) => new WidgetIconsPage(
            provider,
            options,
            settings,
            eventLog));

        var properties = await page.ConfigureTemplateProperties(new WidgetIconsClientProperties());

        Assert.True(properties.AiSuggestionsEnabled);
        Assert.NotEmpty(properties.Icons);
        Assert.NotNull(properties.Font);
        Assert.Null(properties.ErrorMessage);
    }

    [Fact]
    public async Task Returns_what_AIRA_picks_and_logs_the_reply()
    {
        services.Chat.Reply = () => "{\"xperience\":[\"xp-heart\"],\"widget\":[\"icon-heart\"]}";

        var result = await Search();

        Assert.Null(result.ErrorMessage);
        Assert.Equal(["xp-heart"], result.XperienceIcons);
        Assert.Single(result.WidgetIcons);
        Assert.Equal(["AIRA_REPLY"], services.LoggedCodes);
    }

    [Fact]
    public async Task Refuses_an_empty_description()
    {
        var result = await Search("   ");

        Assert.StartsWith("Describe", result.ErrorMessage);
        Assert.Equal(0, services.Chat.Calls);
    }

    [Theory]
    [InlineData(false, null)]
    [InlineData(true, "false")]
    public async Task Does_not_call_AIRA_when_it_is_not_there(bool available, string? setting)
    {
        services.AiraAvailable = available;
        services.EnableAiraSetting = setting;

        var result = await Search();

        Assert.StartsWith("AIRA isn't available", result.ErrorMessage);
        Assert.Equal(0, services.Chat.Calls);
        Assert.Equal(["AIRA_UNAVAILABLE"], services.LoggedCodes);
    }

    [Fact]
    public async Task Says_when_the_credits_have_run_out()
    {
        services.Chat.Reply = () => throw new NoCredits();

        var result = await Search();

        Assert.StartsWith("There aren't enough AIRA credits", result.ErrorMessage);
        Assert.Equal(["NO_CREDITS"], services.LoggedCodes);
    }

    [Fact]
    public async Task Says_when_a_search_fails_and_logs_why()
    {
        services.Chat.Reply = () => "I can't help with that.";

        var result = await Search();

        Assert.StartsWith("The search failed", result.ErrorMessage);
        Assert.Equal(["AIRA_REPLY", "SEARCH_ICONS"], services.LoggedCodes);
    }
}
