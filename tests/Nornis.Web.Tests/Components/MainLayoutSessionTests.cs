using System.Net;
using System.Text;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using MudBlazor.Services;
using Nornis.Web.ApiClient;
using Nornis.Web.Authentication;
using Nornis.Web.Components.Layout;
using Nornis.Web.Services;
using Nornis.Web.State;
using NUnit.Framework;

namespace Nornis.Web.Tests.Components;

/// <summary>
/// 2026-12-16: signing in from the splash page after a month away drew the member app (sidebar,
/// world switcher, a "session has expired" banner) before the redirect to Auth0 landed; and a
/// session whose token died on an open page kept showing everything it had loaded. The layout now
/// draws the member app only for a signed-in circuit whose token the API still accepts.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class MainLayoutSessionTests : BunitContext
{
    private const string PageText = "The page itself";

    private StubHandler _handler = null!;
    private AuthSessionState _authSession = null!;
    private NornisApiClient _api = null!;

    private void Arrange(bool authEnabled, bool signedIn)
    {
        _handler = new StubHandler();
        _authSession = new AuthSessionState();

        var viewAs = new ViewAsState();
        var signal = new ActivitySignal();
        _api = new NornisApiClient(
            new HttpClient(_handler) { BaseAddress = new Uri("http://localhost") }, viewAs, signal,
            _authSession);

        Services.AddMudServices();
        Services.AddSingleton(viewAs);
        Services.AddSingleton(signal);
        Services.AddSingleton(_authSession);
        Services.AddSingleton(_api);
        Services.AddSingleton(new AuthFeature(authEnabled));
        Services.AddSingleton(new QuickSwitcherState());
        Services.AddSingleton(new WorldMenuState());
        Services.AddSingleton(new BreadcrumbState());
        Services.AddSingleton(new GmNoteContext());
        Services.AddSingleton(new OnboardingState(_api));
        Services.AddSingleton(new GmNoteWriter(_api));
        Services.AddSingleton(sp => new ThemeState(sp.GetRequiredService<IJSRuntime>()));
        Services.AddSingleton(sp => new WorldState(_api, viewAs, sp.GetRequiredService<IJSRuntime>()));

        // The auth cascade the router's host provides, and the services AuthorizeView needs.
        var auth = AddAuthorization();
        if (signedIn)
        {
            auth.SetAuthorized("Dave");
        }

        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.Setup<bool>("nornisNav.isTabVisible").SetResult(true);

        Renderer.SetRendererInfo(new RendererInfo("Server", isInteractive: true));
    }

    [TearDown]
    public async Task TearDown() => await DisposeAsync();

    private async Task<IRenderedComponent<LayoutHost>> RenderLayoutAsync()
    {
        var cut = Render<LayoutHost>();
        await WaitForQuietAsync();
        return cut;
    }

    /// <summary>The layout as the router hosts it, with a page for a body.</summary>
    private sealed class LayoutHost : ComponentBase
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<MainLayout>(0);
            builder.AddComponentParameter(1, nameof(MainLayout.Body),
                (RenderFragment)(page => page.AddMarkupContent(0, $"<p class=\"the-page\">{PageText}</p>")));
            builder.CloseComponent();
        }
    }

    private static async Task WaitForQuietAsync()
    {
        for (var i = 0; i < 10; i++)
        {
            await Task.Yield();
            await Task.Delay(5);
        }
    }

    [Test]
    public async Task ASignedInMember_SeesTheAppAndThePage()
    {
        Arrange(authEnabled: true, signedIn: true);

        var cut = await RenderLayoutAsync();

        Assert.Multiple(() =>
        {
            Assert.That(cut.Markup, Does.Contain(PageText));
            Assert.That(cut.FindAll(".nornis-sidebar"), Is.Not.Empty);
            Assert.That(cut.Markup, Does.Not.Contain("Your session has ended"));
        });
    }

    [Test]
    public async Task ASignedOutVisitor_GetsThePageAlone_AndTheApiIsNeverCalled()
    {
        // The page here is RedirectToLogin on its way to Auth0. Nothing of the member app may be
        // drawn around it, and nothing may ask the API for this visitor's worlds.
        Arrange(authEnabled: true, signedIn: false);

        var cut = await RenderLayoutAsync();

        Assert.Multiple(() =>
        {
            Assert.That(cut.Markup, Does.Contain(PageText));
            Assert.That(cut.FindAll(".nornis-sidebar"), Is.Empty);
            Assert.That(cut.FindAll(".nornis-topbar"), Is.Empty);
            Assert.That(_handler.Requests, Is.Empty);
        });
    }

    [Test]
    public async Task LocalDev_WithoutSignIn_StillSeesTheApp()
    {
        // No Auth0 locally: everyone is the dev user, and the circuit carries no sign-in to check.
        Arrange(authEnabled: false, signedIn: false);

        var cut = await RenderLayoutAsync();

        Assert.Multiple(() =>
        {
            Assert.That(cut.Markup, Does.Contain(PageText));
            Assert.That(cut.FindAll(".nornis-sidebar"), Is.Not.Empty);
        });
    }

    [Test]
    public async Task AWorldListTheApiRefuses_ShowsTheSessionEndedPanel_NotAnEmptyApp()
    {
        // Before: a 401 on the world list left the app up with "No world yet" and a banner.
        Arrange(authEnabled: true, signedIn: true);
        _handler.Unauthorized = true;

        var cut = await RenderLayoutAsync();

        Assert.Multiple(() =>
        {
            Assert.That(cut.Markup, Does.Contain("Your session has ended"));
            Assert.That(cut.Markup, Does.Not.Contain(PageText));
            Assert.That(cut.Markup, Does.Not.Contain("No world"));
            Assert.That(cut.FindAll(".nornis-sidebar"), Is.Empty);
        });
    }

    [Test]
    public async Task ASessionThatDiesOnAnOpenPage_HidesThePageAndTheSidebar()
    {
        Arrange(authEnabled: true, signedIn: true);
        var cut = await RenderLayoutAsync();
        Assert.That(cut.Markup, Does.Contain(PageText), "arranged: the page is up");

        _handler.Unauthorized = true;
        await cut.InvokeAsync(() => _api.GetWorldsAsync());
        await WaitForQuietAsync();

        Assert.Multiple(() =>
        {
            Assert.That(cut.Markup, Does.Contain("Your session has ended"));
            Assert.That(cut.Markup, Does.Contain("Sign in again"));
            Assert.That(cut.Markup, Does.Not.Contain(PageText));
            Assert.That(cut.Markup, Does.Not.Contain("Vespergale Reach"), "the world switcher goes too");
        });
    }

    [Test]
    public async Task ARecoveredSession_PutsTheAppBack()
    {
        // A failed token refresh can be transient (an Auth0 blip). The panel's probe, or any call,
        // goes back through the refresher; one working answer brings the app back by itself.
        Arrange(authEnabled: true, signedIn: true);
        _handler.Unauthorized = true;
        var cut = await RenderLayoutAsync();
        Assert.That(cut.Markup, Does.Contain("Your session has ended"), "arranged: ended");

        _handler.Unauthorized = false;
        await cut.InvokeAsync(() => _api.GetWorldsAsync());
        await WaitForQuietAsync();

        Assert.Multiple(() =>
        {
            Assert.That(cut.Markup, Does.Not.Contain("Your session has ended"));
            Assert.That(cut.FindAll(".nornis-sidebar"), Is.Not.Empty);
            Assert.That(cut.Markup, Does.Contain("Vespergale Reach"),
                "the world list the API refused is fetched again, not left empty");
            Assert.That(cut.Markup, Does.Contain(PageText));
        });
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        public Guid WorldId { get; } = Guid.NewGuid();
        public bool Unauthorized { get; set; }
        public List<string> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var path = request.RequestUri!.AbsolutePath;
            Requests.Add(path);

            if (Unauthorized)
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized));
            }

            if (path == "/api/worlds")
            {
                return Task.FromResult(Json(
                    $$"""
                    [{"id":"{{WorldId}}","name":"Vespergale Reach","description":null,"gameSystem":null,"myRole":"GM"}]
                    """));
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        }

        private static HttpResponseMessage Json(string body) => new(HttpStatusCode.OK)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
    }
}
