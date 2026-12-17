/*
 * Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0)
 * See https://github.com/aspnet-contrib/AspNet.Security.OAuth.Providers
 * for more information concerning the license and the contributors participating to this project.
 */

using System.Security.Claims;
using static AspNet.Security.OAuth.EpicGames.EpicGamesAuthenticationConstants;

namespace AspNet.Security.OAuth.EpicGames;

/// <summary>
/// Defines a set of options used by <see cref="EpicGamesAuthenticationHandler"/>.
/// </summary>
public class EpicGamesAuthenticationOptions : OAuthOptions
{
    public EpicGamesAuthenticationOptions()
    {
        ClaimsIssuer = EpicGamesAuthenticationDefaults.Issuer;
        CallbackPath = EpicGamesAuthenticationDefaults.CallbackPath;

        AuthorizationEndpoint = EpicGamesAuthenticationDefaults.AuthorizationEndpoint;
        TokenEndpoint = EpicGamesAuthenticationDefaults.TokenEndpoint;
        UserInformationEndpoint = EpicGamesAuthenticationDefaults.UserInformationEndpoint;

        Scope.Add(Scopes.BasicProfile);

        ClaimActions.MapJsonKey(ClaimTypes.NameIdentifier, "accountId");
        ClaimActions.MapJsonKey(ClaimTypes.Name, "displayName");
        ClaimActions.MapJsonKey(ClaimTypes.Country, "country");
        ClaimActions.MapJsonKey(Claims.PreferredLanguage, "preferredLanguage");
    }

    /// <summary>
    /// Gets or sets the optional deployment ID to send to the token endpoint.
    /// If the deployment is not public, only users who have been entitled to it will be able to sign in.
    /// The default value of this property is <see langword="null"/>.
    /// </summary>
    public string? DeploymentId { get; set; }
}
