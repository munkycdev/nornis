using System.Net;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using NUnit.Framework;

namespace Nornis.Web.Tests.Navigation;

/// <summary>
/// What a former host still answers and what it sends on, asked of the app itself rather than of
/// the middleware alone: which endpoints count as pages is decided by how Program maps them.
/// </summary>
[TestFixture]
public class FormerHostRedirectTests
{
    private const string Former = "https://nornis.app";
    private const string Current = "https://nornis.munkyc.dev";

    private WebApplicationFactory<Program> _moved = null!;

    private static WebApplicationFactory<Program> App(params (string Key, string Value)[] settings) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
        {
            foreach (var (key, value) in settings)
            {
                host.UseSetting(key, value);
            }

            // Sign-in wants a key blob and Auth0's metadata. No test may go out for either.
            host.ConfigureTestServices(services =>
            {
                services.PostConfigure<KeyManagementOptions>(options => options.XmlRepository = null);
                services.PostConfigureAll<OpenIdConnectOptions>(options =>
                    options.ConfigurationManager = new StaticConfigurationManager<OpenIdConnectConfiguration>(
                        new OpenIdConnectConfiguration { AuthorizationEndpoint = "https://auth.example.test/authorize" }));
            });
        });

    [OneTimeSetUp]
    public void OneTimeSetUp() => _moved = App(
        ("Site:PublicUrl", Current),
        ("Site:FormerHosts:0", "nornis.app"),
        ("Auth0:Domain", "auth.example.test"),
        ("Auth0:ClientId", "client"),
        ("Auth0:ClientSecret", "secret"),
        ("DataProtection:KeyBlobUri", "https://example.blob.core.windows.net/keys/keys.xml"));

    [OneTimeTearDown]
    public async Task OneTimeTearDown() => await _moved.DisposeAsync();

    private static async Task<HttpResponseMessage> SendAsync(
        WebApplicationFactory<Program> app, string url, HttpMethod? method = null)
    {
        using var client = app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        return await client.SendAsync(new HttpRequestMessage(method ?? HttpMethod.Get, url));
    }

    [TestCase("/", "/")]
    [TestCase("/welcome", "/welcome")]
    [TestCase("/invite/abc123", "/invite/abc123")]
    [TestCase("/w/black-harbor/codex?type=Character", "/w/black-harbor/codex?type=Character")]
    [TestCase("/codex/captain%20voss", "/codex/captain%20voss")]
    [TestCase("/account/login?returnUrl=%2Fdashboard", "/account/login?returnUrl=%2Fdashboard")]
    public async Task APageAtTheFormerHost_LeadsToTheSamePageAtTheNewOne(string asked, string expected)
    {
        using var response = await SendAsync(_moved, Former + asked);

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Found));
            Assert.That(response.Headers.Location?.OriginalString, Is.EqualTo(Current + expected));
        });
    }

    [Test]
    public async Task PlainHttpAtTheFormerHost_ReachesTheNewAddressInOneHop()
    {
        using var response = await SendAsync(_moved, "http://nornis.app/welcome");

        Assert.That(response.Headers.Location?.OriginalString, Is.EqualTo($"{Current}/welcome"));
    }

    [Test]
    public async Task HeadIsAPageVisitToo()
    {
        using var response = await SendAsync(_moved, $"{Former}/welcome", HttpMethod.Head);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Found));
    }

    // Each of these breaks something if it moves: the platform's probe, a sign-in already under
    // way, an open tab's circuit and its assets, a public world's picture on somebody else's page.
    [TestCase("GET", "/health")]
    [TestCase("GET", "/signin-oidc")]
    [TestCase("GET", "/signout-callback-oidc")]
    [TestCase("GET", "/account/logout")]
    [TestCase("POST", "/_blazor/negotiate?negotiateVersion=1")]
    [TestCase("GET", "/_blazor")]
    [TestCase("GET", "/_framework/blazor.web.js")]
    [TestCase("GET", "/app.css")]
    [TestCase("GET", "/w/black-harbor/art")]
    [TestCase("POST", "/welcome")]
    public async Task EverythingElse_StillAnswersAtTheFormerHost(string method, string path)
    {
        using var response = await SendAsync(_moved, Former + path, new HttpMethod(method));

        Assert.That(response.Headers.Location?.OriginalString ?? "", Does.Not.StartWith(Current));
    }

    [TestCase("https://nornis.munkyc.dev/welcome")]
    [TestCase("https://ca-nornis-web.example.azurecontainerapps.io/welcome")]
    public async Task AHostThatIsNotAFormerOne_ServesThePage(string url)
    {
        using var response = await SendAsync(_moved, url);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task AsShipped_NothingRedirects()
    {
        await using var app = App();

        using var response = await SendAsync(app, $"{Former}/welcome");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task OnceTheMoveIsSettled_TheRedirectIsPermanent()
    {
        await using var app = App(
            ("Site:PublicUrl", Current), ("Site:FormerHosts:0", "nornis.app"), ("Site:MovedPermanently", "true"));

        using var response = await SendAsync(app, $"{Former}/welcome");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.MovedPermanently));
    }
}
