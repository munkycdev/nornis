using Microsoft.AspNetCore.Components.Endpoints;
using Microsoft.AspNetCore.Http.Extensions;

namespace Nornis.Web.Navigation;

/// <summary>
/// Sends a page visit at one of the site's former hosts to the same page at its public address.
///
/// Page visits only. Everything else keeps answering at both hosts: an Auth0 callback carries a
/// cookie set on the host the sign-in began at, a tab left open still needs its circuit, its
/// images and its uploads, and the platform's probe expects a 200.
/// </summary>
public static class FormerHostRedirect
{
    /// <summary>
    /// Marks an endpoint that isn't a Razor page but is somewhere a person goes, so it moves too.
    /// Starting a sign-in is one: begun at the old host it would end with a session there, on a
    /// page that redirects to the new host, where the visitor is signed out.
    /// </summary>
    public static TBuilder MovesWithTheSite<TBuilder>(this TBuilder endpoint) where TBuilder : IEndpointConventionBuilder =>
        endpoint.WithMetadata(PageVisit.Instance);

    public static IApplicationBuilder UseFormerHostRedirect(this IApplicationBuilder app, SiteAddress site) =>
        app.Use((context, next) =>
        {
            var request = context.Request;
            if (!site.IsFormerHost(request.Host.Host) || !IsPageVisit(context))
            {
                return next(context);
            }

            context.Response.Redirect(
                UriHelper.BuildAbsolute(Uri.UriSchemeHttps, site.Host, request.PathBase, request.Path, request.QueryString),
                site.MovedPermanently);
            return Task.CompletedTask;
        });

    private static bool IsPageVisit(HttpContext context) =>
        (HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method))
        && context.GetEndpoint()?.Metadata is { } metadata
        && (metadata.GetMetadata<ComponentTypeMetadata>() is not null || metadata.GetMetadata<PageVisit>() is not null);

    private sealed class PageVisit
    {
        public static readonly PageVisit Instance = new();
    }
}
