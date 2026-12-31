/*
 * Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0)
 * See https://github.com/aspnet-contrib/AspNet.Security.OAuth.Providers
 * for more information concerning the license and the contributors participating to this project.
 */

using System.Security.Claims;
using static AspNet.Security.OAuth.AnyOAuth.AnyOAuthAuthenticationConstants;

namespace AspNet.Security.OAuth.AnyOAuth;

/// <summary>
/// Defines a set of options used by <see cref="AnyOAuthAuthenticationHandler"/>.
/// </summary>
public class AnyOAuthAuthenticationOptions : OAuthOptions
{
    public AnyOAuthAuthenticationOptions()
    {
        UsePkce = true;

        ClaimsIssuer = AnyOAuthAuthenticationDefaults.Issuer;
        CallbackPath = AnyOAuthAuthenticationDefaults.CallbackPath;

        AuthorizationEndpoint = AnyOAuthAuthenticationDefaults.AuthorizationEndpoint;
        TokenEndpoint = AnyOAuthAuthenticationDefaults.TokenEndpoint;
        UserInformationEndpoint = AnyOAuthAuthenticationDefaults.UserInformationEndpoint;

        Scope.Add("profile");

        ClaimActions.MapJsonKey(ClaimTypes.NameIdentifier, "subject");
        ClaimActions.MapJsonKey(ClaimTypes.Name, "name");
        ClaimActions.MapJsonKey(ClaimTypes.Email, "email");
        ClaimActions.MapJsonKey(Claims.Username, "username");
        ClaimActions.MapJsonKey(Claims.EmailVerified, "emailVerified");
        ClaimActions.MapJsonKey(Claims.AvatarUrl, "avatarUrl");
    }
}
