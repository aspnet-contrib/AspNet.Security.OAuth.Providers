/*
 * Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0)
 * See https://github.com/aspnet-contrib/AspNet.Security.OAuth.Providers
 * for more information concerning the license and the contributors participating to this project.
 */

namespace AspNet.Security.OAuth.EpicGames;

/// <summary>
/// Contains constants specific to the <see cref="EpicGamesAuthenticationHandler"/>.
/// </summary>
public static class EpicGamesAuthenticationConstants
{
    public static class Claims
    {
        public const string PreferredLanguage = "urn:epicgames:preferred_language";
    }

    public static class Scopes
    {
        public const string BasicProfile = "basic_profile";
        public const string Country = "country";
        public const string FriendsList = "friends_list";
        public const string Presence = "presence";
    }
}
