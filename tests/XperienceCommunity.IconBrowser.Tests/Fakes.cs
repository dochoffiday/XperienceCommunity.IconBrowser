using System.ClientModel;
using System.Reflection;
using CMS.Core;
using Kentico.Aira.Client;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace XperienceCommunity.IconBrowser.Tests;

// Stands in for an interface of Kentico's: every call goes to the handler.
public class Fake : DispatchProxy
{
    private Func<MethodInfo, object?[], object?> handler = null!;

    public static T Of<T>(Func<MethodInfo, object?[], object?> handler)
        where T : class
    {
        var proxy = Create<T, Fake>();

        ((Fake)(object)proxy).handler = handler;

        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        return handler(targetMethod!, args ?? []);
    }
}

public sealed class FakeChat : IChatClient
{
    public Func<string> Reply { get; set; } = () => "{}";

    public List<ChatMessage> LastMessages { get; private set; } = [];

    public int Calls { get; private set; }

    public string Instructions => LastMessages[0].Text.Replace("\r", string.Empty);

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        Calls++;
        LastMessages = messages.ToList();

        return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, Reply())));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException();
    }

    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        return null;
    }

    public void Dispose()
    {
    }
}

public sealed class NoCredits : ClientResultException
{
    public NoCredits()
        : base("no credits")
    {
        Status = 402;
    }
}

// The services an Icon Browser page is built from.
public sealed class PageServices
{
    public const string CHAT_KEY = "Aira:aira-default";

    public FakeChat Chat { get; } = new();

    public IconBrowserOptions Options { get; } = new() { EnableAiSuggestions = true };

    public bool AiraAvailable { get; set; } = true;

    public string? EnableAiraSetting { get; set; }

    public List<string> LoggedCodes { get; } = [];

    public T Create<T>(Func<IServiceProvider, IOptions<IconBrowserOptions>, IAppSettingsService, IEventLogService, T> create)
    {
        var airaClient = Fake.Of<IAiraClient>((method, _) => method.Name == "IsAvailable"
            ? new ValueTask<bool>(AiraAvailable)
            : throw new NotSupportedException(method.Name));

        var services = new ServiceCollection()
            .AddKeyedSingleton<IChatClient>(CHAT_KEY, Chat)
            .AddSingleton(airaClient)
            .BuildServiceProvider();

        var settings = Fake.Of<IAppSettingsService>((method, _) => method.Name == "get_Item" ? EnableAiraSetting : null);

        var eventLog = Fake.Of<IEventLogService>((_, arguments) =>
        {
            if (arguments.FirstOrDefault() is EventLogData data)
            {
                LoggedCodes.Add(data.EventCode);
            }

            return null;
        });

        return create(
            services,
            Microsoft.Extensions.Options.Options.Create(Options),
            settings,
            eventLog);
    }
}
