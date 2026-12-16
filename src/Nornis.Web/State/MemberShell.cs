namespace Nornis.Web.State;

/// <summary>What <c>MainLayout</c> may draw around the page.</summary>
public enum MemberShellView
{
    /// <summary>The member app: sidebar, world switcher, top bar, quick switcher, the page.</summary>
    Full,

    /// <summary>
    /// The page alone, with nothing of the member app around it. For a visitor who is not signed
    /// in: the page is <c>RedirectToLogin</c> on its way to Auth0, or an anonymous page such as
    /// <c>/Error</c> that happens to use this layout.
    /// </summary>
    Bare,

    /// <summary>
    /// Neither the page nor the sidebar: only the "session has ended" panel. The API has turned the
    /// circuit's token down, so what is on screen can no longer be shown to whoever is in front of it.
    /// </summary>
    SessionEnded,
}

/// <summary>
/// The one place that decides whether the member app is shown. Its two inputs come from two
/// different places on purpose: who the circuit was opened for (the cookie), and whether the API
/// still accepts the circuit's token (<see cref="AuthSessionState"/>). Either can be the one that
/// says no.
///
/// <para>Two leaks it closes, both seen on 2026-12-16. A signed-out visitor following a link to a
/// member page inside the splash page's circuit got <c>AuthorizeRouteView</c>'s not-authorized
/// content wrapped in this layout, so the sidebar drew and polled the API before the redirect to
/// Auth0 landed. And a session whose token died while a page was open kept showing everything it
/// had loaded, with only a banner in the sidebar to say so.</para>
/// </summary>
public static class MemberShell
{
    /// <param name="authEnabled">
    /// False in local dev, where there is no sign-in and the API's dev bypass answers everything.
    /// </param>
    /// <param name="signedIn">The circuit's own authentication state.</param>
    /// <param name="sessionExpired"><see cref="AuthSessionState.Expired"/>.</param>
    public static MemberShellView Decide(bool authEnabled, bool signedIn, bool sessionExpired) =>
        // Signed out wins: there is no session to end, and the page is already redirecting.
        authEnabled && !signedIn ? MemberShellView.Bare
        : sessionExpired ? MemberShellView.SessionEnded
        : MemberShellView.Full;
}
