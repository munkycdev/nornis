using Microsoft.Extensions.Configuration;
using Nornis.Web.Navigation;
using NUnit.Framework;

namespace Nornis.Web.Tests.Navigation;

/// <summary>
/// The site's public address, and the settings that would strand or loop every visitor.
/// </summary>
[TestFixture]
public class SiteAddressTests
{
    [TestCase("https://nornis.app")]
    [TestCase("https://nornis.app/")]
    public void PublicWorldLinks_AreBuiltOnTheConfiguredAddress(string publicUrl)
    {
        var site = new SiteAddress(publicUrl);

        Assert.Multiple(() =>
        {
            Assert.That(site.PublicWorldPrefix, Is.EqualTo("nornis.app/w/"));
            Assert.That(site.PublicWorldUrl(" Black-Harbor "), Is.EqualTo("https://nornis.app/w/black-harbor"));
        });
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("nornis.app")]
    [TestCase("http://nornis.app")]
    [TestCase("https://nornis.app/w")]
    public void AnAddressThatIsNotAnHttpsOrigin_RefusesToStart(string? publicUrl)
    {
        Assert.That(() => new SiteAddress(publicUrl), Throws.InvalidOperationException.With.Message.Contains("PublicUrl"));
    }

    [TestCase("nornis.app")]
    [TestCase("NORNIS.app")]
    public void AFormerHostThatIsThePublicAddress_RefusesToStart(string formerHost)
    {
        // Turning the redirect on before the address has moved: every page would redirect to itself.
        Assert.That(() => new SiteAddress("https://nornis.app", [formerHost]),
            Throws.InvalidOperationException.With.Message.Contains("redirect to itself"));
    }

    [TestCase("https://nornis.app")]
    [TestCase("nornis.app/")]
    [TestCase("")]
    public void AFormerHostThatIsNotABareHostName_RefusesToStart(string formerHost)
    {
        // It would match no request, so the redirect would look switched on and never happen.
        Assert.That(() => new SiteAddress("https://nornis.munkyc.dev", [formerHost]),
            Throws.InvalidOperationException.With.Message.Contains("bare host names"));
    }

    [Test]
    public void Configuration_IsReadTheWayTheContainerAppSetsIt()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Site:PublicUrl"] = "https://nornis.munkyc.dev",
                ["Site:FormerHosts:0"] = "nornis.app",
                ["Site:MovedPermanently"] = "true",
            })
            .Build();

        var site = SiteAddress.From(configuration);

        Assert.Multiple(() =>
        {
            Assert.That(site.Host.Value, Is.EqualTo("nornis.munkyc.dev"));
            Assert.That(site.IsFormerHost("Nornis.App"), Is.True);
            Assert.That(site.IsFormerHost("nornis.munkyc.dev"), Is.False);
            Assert.That(site.MovedPermanently, Is.True);
        });
    }
}
