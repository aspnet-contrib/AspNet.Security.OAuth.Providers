/*
 * Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0)
 * See https://github.com/aspnet-contrib/AspNet.Security.OAuth.Providers
 * for more information concerning the license and the contributors participating to this project.
 */

using AspNet.Security.OAuth.EpicGames;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Extension methods to add Epic Games authentication capabilities to an HTTP application pipeline.
/// </summary>
public static class EpicGamesAuthenticationExtensions
{
    /// <summary>
    /// Adds <see cref="EpicGamesAuthenticationHandler"/> to the specified
    /// <see cref="AuthenticationBuilder"/>, which enables Epic Games authentication capabilities.
    /// </summary>
    /// <param name="builder">The authentication builder.</param>
    /// <returns>The <see cref="AuthenticationBuilder"/>.</returns>
    public static AuthenticationBuilder AddEpicGames([NotNull] this AuthenticationBuilder builder)
    {
        return builder.AddEpicGames(EpicGamesAuthenticationDefaults.AuthenticationScheme, options => { });
    }

    /// <summary>
    /// Adds <see cref="EpicGamesAuthenticationHandler"/> to the specified
    /// <see cref="AuthenticationBuilder"/>, which enables Epic Games authentication capabilities.
    /// </summary>
    /// <param name="builder">The authentication builder.</param>
    /// <param name="configuration">The delegate used to configure the Epic Games options.</param>
    /// <returns>The <see cref="AuthenticationBuilder"/>.</returns>
    public static AuthenticationBuilder AddEpicGames(
        [NotNull] this AuthenticationBuilder builder,
        [NotNull] Action<EpicGamesAuthenticationOptions> configuration)
    {
        return builder.AddEpicGames(EpicGamesAuthenticationDefaults.AuthenticationScheme, configuration);
    }

    /// <summary>
    /// Adds <see cref="EpicGamesAuthenticationHandler"/> to the specified
    /// <see cref="AuthenticationBuilder"/>, which enables Epic Games authentication capabilities.
    /// </summary>
    /// <param name="builder">The authentication builder.</param>
    /// <param name="scheme">The authentication scheme associated with this instance.</param>
    /// <param name="configuration">The delegate used to configure the Epic Games options.</param>
    /// <returns>The <see cref="AuthenticationBuilder"/>.</returns>
    public static AuthenticationBuilder AddEpicGames(
        [NotNull] this AuthenticationBuilder builder,
        [NotNull] string scheme,
        [NotNull] Action<EpicGamesAuthenticationOptions> configuration)
    {
        return builder.AddEpicGames(scheme, EpicGamesAuthenticationDefaults.DisplayName, configuration);
    }

    /// <summary>
    /// Adds <see cref="EpicGamesAuthenticationHandler"/> to the specified
    /// <see cref="AuthenticationBuilder"/>, which enables Epic Games authentication capabilities.
    /// </summary>
    /// <param name="builder">The authentication builder.</param>
    /// <param name="scheme">The authentication scheme associated with this instance.</param>
    /// <param name="caption">The optional display name associated with this instance.</param>
    /// <param name="configuration">The delegate used to configure the Epic Games options.</param>
    /// <returns>The <see cref="AuthenticationBuilder"/>.</returns>
    public static AuthenticationBuilder AddEpicGames(
        [NotNull] this AuthenticationBuilder builder,
        [NotNull] string scheme,
        [CanBeNull] string caption,
        [NotNull] Action<EpicGamesAuthenticationOptions> configuration)
    {
        return builder.AddOAuth<EpicGamesAuthenticationOptions, EpicGamesAuthenticationHandler>(scheme, caption, configuration);
    }
}
