using System.Text.RegularExpressions;
using Bunit;
using Nornis.Web.Components.Layout;
using NUnit.Framework;

namespace Nornis.Web.Tests.Components;

/// <summary>
/// The bar's two fonts are cut down to the letters it uses. A reworded bar would show the missing
/// letters in another face, which nobody notices in review, so the wording is pinned to the cut.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class MunkycBarTests : BunitContext
{
    [Test]
    public void TheWordsAreTheOnesTheFontsWereCutFor()
    {
        var bar = Render<MunkycBar>().Find("a.munkyc-bar");

        Assert.Multiple(() =>
        {
            Assert.That(bar.GetAttribute("href"), Is.EqualTo("https://munkyc.dev"));
            Assert.That(Regex.Replace(bar.TextContent.Trim(), @"\s+", " "), Is.EqualTo("MUNKYC this app has siblings"));
        });
    }
}
