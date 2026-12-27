namespace Nornis.Web.Navigation;

/// <summary>
/// The address the public knows this site by, and the older ones that lead to it. The one place
/// that address lives: links meant to be shared, and the redirect from a former host, read it here.
///
/// A mistake here would send every visitor round in a circle or to nowhere, so a bad setting
/// refuses to start instead: the new revision fails and the running one keeps serving.
/// </summary>
public sealed class SiteAddress
{
    public const string SectionName = "Site";

    private readonly Uri _publicUrl;
    private readonly HashSet<string> _formerHosts;

    /// <param name="publicUrl">The site's https origin, e.g. <c>https://nornis.app</c>.</param>
    /// <param name="formerHosts">
    /// Host names the site used to have, whose page visits go to <paramref name="publicUrl"/>.
    /// Empty means nothing redirects. Named one by one, rather than "every other host", so the
    /// container app's own address and the platform's probes are never caught by it.
    /// </param>
    /// <param name="movedPermanently">
    /// Whether the redirect is a 301, which browsers may keep forever, or a 302, which they don't.
    /// </param>
    public SiteAddress(string? publicUrl, IEnumerable<string>? formerHosts = null, bool movedPermanently = false)
    {
        if (!Uri.TryCreate(publicUrl, UriKind.Absolute, out var url) || url.Scheme != Uri.UriSchemeHttps || url.PathAndQuery != "/")
        {
            throw new InvalidOperationException(
                $"{SectionName}:PublicUrl must be an https origin such as https://nornis.app, not '{publicUrl}'.");
        }

        _publicUrl = url;
        _formerHosts = new HashSet<string>(formerHosts ?? [], StringComparer.OrdinalIgnoreCase);
        MovedPermanently = movedPermanently;

        if (_formerHosts.FirstOrDefault(host => Uri.CheckHostName(host) == UriHostNameType.Unknown) is { } malformed)
        {
            throw new InvalidOperationException(
                $"{SectionName}:FormerHosts takes bare host names such as nornis.app, not '{malformed}'.");
        }

        if (_formerHosts.Contains(url.Host))
        {
            throw new InvalidOperationException(
                $"{SectionName}:FormerHosts names {url.Host}, which is also the public address. It would redirect to itself.");
        }
    }

    public static SiteAddress From(IConfiguration configuration)
    {
        var section = configuration.GetSection(SectionName);
        return new SiteAddress(
            section["PublicUrl"],
            section.GetSection("FormerHosts").Get<string[]>(),
            section.GetValue<bool>("MovedPermanently"));
    }

    public bool MovedPermanently { get; }

    /// <summary>The host a request must name to be at the public address.</summary>
    public HostString Host => new(_publicUrl.Authority);

    /// <summary>What comes before a public world's slug, as shown to a reader: no scheme.</summary>
    public string PublicWorldPrefix => $"{_publicUrl.Authority}/w/";

    /// <summary>A public world's address, to share.</summary>
    public string PublicWorldUrl(string slug) => $"{_publicUrl}w/{slug.Trim().ToLowerInvariant()}";

    public bool IsFormerHost(string host) => _formerHosts.Contains(host);
}
