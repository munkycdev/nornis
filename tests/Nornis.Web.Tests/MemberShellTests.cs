using Nornis.Web.State;
using NUnit.Framework;

namespace Nornis.Web.Tests;

/// <summary>
/// The rule <c>MainLayout</c> draws by: the member app only for a signed-in circuit whose token
/// the API still accepts. Signed out wins over expired, because there is no session to end and
/// the page is already on its way to Auth0. Locally there is no sign-in to check.
/// </summary>
[TestFixture]
public class MemberShellTests
{
    [TestCase(true, true, false, MemberShellView.Full)]
    [TestCase(true, true, true, MemberShellView.SessionEnded)]
    [TestCase(true, false, false, MemberShellView.Bare)]
    [TestCase(true, false, true, MemberShellView.Bare)]
    [TestCase(false, false, false, MemberShellView.Full)]
    [TestCase(false, true, false, MemberShellView.Full)]
    [TestCase(false, false, true, MemberShellView.SessionEnded)]
    public void TheView_FollowsSignInThenSession(bool authEnabled, bool signedIn, bool expired, MemberShellView expected) =>
        Assert.That(MemberShell.Decide(authEnabled, signedIn, expired), Is.EqualTo(expected));
}
