/*
 * Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0)
 * See https://github.com/aspnet-contrib/AspNet.Security.OAuth.Providers
 * for more information concerning the license and the contributors participating to this project.
 */

namespace AspNet.Security.OAuth.AnyOAuth;

/// <summary>
/// Contains constants specific to the <see cref="AnyOAuthAuthenticationHandler"/>.
/// </summary>
public static class AnyOAuthAuthenticationConstants
{
    public static class Claims
    {
        public const string Username = "urn:anyoauth:username";

        public const string EmailVerified = "urn:anyoauth:email_verified";

        public const string AvatarUrl = "urn:anyoauth:avatar_url";
    }
}
