/*
 * Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0)
 * See https://github.com/aspnet-contrib/AspNet.Security.OAuth.Providers
 * for more information concerning the license and the contributors participating to this project.
 */

using Microsoft.AspNetCore.WebUtilities;

namespace AspNet.Security.OAuth.AnyOAuth;

public class AnyOAuthTests(ITestOutputHelper outputHelper) : OAuthTests<AnyOAuthAuthenticationOptions>(outputHelper)
{
    public override string DefaultScheme => AnyOAuthAuthenticationDefaults.AuthenticationScheme;

    protected internal override void RegisterAuthentication(AuthenticationBuilder builder)
    {
        builder.AddAnyOAuth(options => ConfigureDefaults(builder, options));
    }

    [Theory]
    [InlineData(ClaimTypes.NameIdentifier, "usr_anyoauth_123")]
    [InlineData(ClaimTypes.Name, "Marty McFly")]
    [InlineData(ClaimTypes.Email, "marty@hillvalley.com")]
    [InlineData(AnyOAuthAuthenticationConstants.Claims.Username, "marty_mcfly")]
    [InlineData(AnyOAuthAuthenticationConstants.Claims.EmailVerified, "True")]
    [InlineData(AnyOAuthAuthenticationConstants.Claims.AvatarUrl, "https://cdn.anyoauth.com/avatars/marty.png")]
    public async Task Can_Sign_In_Using_AnyOAuth(string claimType, string claimValue)
        => await AuthenticateUserAndAssertClaimValue(claimType, claimValue);

    [Fact]
    public async Task BuildChallengeUrl_Generates_Correct_Url()
    {
        // Arrange
        var options = new AnyOAuthAuthenticationOptions();

        options.UsePkce.ShouldBeTrue();

        var redirectUrl = "https://my-site.local/signin-anyoauth";

        // Act
        Uri actual = await BuildChallengeUriAsync(
            options,
            redirectUrl,
            (options, loggerFactory, encoder) => new AnyOAuthAuthenticationHandler(options, loggerFactory, encoder));

        // Assert
        actual.ShouldNotBeNull();
        actual.ToString().ShouldStartWith("https://api.anyoauth.com/authorize?");

        var query = QueryHelpers.ParseQuery(actual.Query);

        query.ShouldContainKey("state");
        query.ShouldContainKeyAndValue("client_id", options.ClientId);
        query.ShouldContainKeyAndValue("redirect_uri", redirectUrl);
        query.ShouldContainKeyAndValue("response_type", "code");
        query.ShouldContainKeyAndValue("scope", "profile");
        query.ShouldContainKeyAndValue(OAuthConstants.CodeChallengeMethodKey, "S256");
        query[OAuthConstants.CodeChallengeKey].ToString().Length.ShouldBe(43);
        query.ShouldNotContainKey("provider");
    }
}
