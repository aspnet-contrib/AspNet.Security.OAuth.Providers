/*
 * Licensed under the Apache License, Version 2.0 (http://www.apache.org/licenses/LICENSE-2.0)
 * See https://github.com/aspnet-contrib/AspNet.Security.OAuth.Providers
 * for more information concerning the license and the contributors participating to this project.
 */

using System.Net.Http.Headers;
using System.Text;
using JustEat.HttpClientInterception;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;
using static AspNet.Security.OAuth.EpicGames.EpicGamesAuthenticationConstants;

namespace AspNet.Security.OAuth.EpicGames;

public class EpicGamesTests(ITestOutputHelper outputHelper) : OAuthTests<EpicGamesAuthenticationOptions>(outputHelper)
{
    private const string TokenEndpoint = "https://api.epicgames.dev/epic/oauth/v2/token";

    public override string DefaultScheme => EpicGamesAuthenticationDefaults.AuthenticationScheme;

    protected internal override void RegisterAuthentication(AuthenticationBuilder builder)
    {
        builder.AddEpicGames(options => ConfigureDefaults(builder, options));
    }

    [Theory]
    [InlineData(ClaimTypes.NameIdentifier, "9626f441055349ce8cb7d7d5a483eaa2")]
    [InlineData(ClaimTypes.Name, "John Smith")]
    [InlineData(ClaimTypes.Country, "SK")]
    [InlineData(Claims.PreferredLanguage, "en")]
    public async Task Can_Sign_In_Using_Epic_Games(string claimType, string claimValue)
        => await AuthenticateUserAndAssertClaimValue(claimType, claimValue);

    [Fact]
    public async Task Token_Request_Uses_Basic_Authentication_Without_Url_Encoding_Credentials()
    {
        // Arrange
        const string clientSecret = "my/client+secret=";
        var (headers, _) = InterceptTokenExchange();

        void ConfigureServices(IServiceCollection services)
        {
            services.PostConfigureAll<EpicGamesAuthenticationOptions>(options => options.ClientSecret = clientSecret);
        }

        using var server = CreateTestServer(ConfigureServices);

        // Act
        await AuthenticateUserAsync(server);

        // Assert
        var expected = Convert.ToBase64String(Encoding.ASCII.GetBytes("my-client-id:" + clientSecret));

        headers.ShouldContainKey("Authorization");
        headers["Authorization"].ShouldBe(new AuthenticationHeaderValue("Basic", expected));
    }

    [Fact]
    public async Task Token_Request_Does_Not_Send_Client_Credentials_In_Body_Or_Deployment_Id_By_Default()
    {
        // Arrange
        var (_, parameters) = InterceptTokenExchange();

        using var server = CreateTestServer();

        // Act
        await AuthenticateUserAsync(server);

        // Assert
        parameters.ShouldContainKeyAndValue("grant_type", "authorization_code");
        parameters.ShouldContainKey("code");
        parameters.ShouldNotContainKey("client_id");
        parameters.ShouldNotContainKey("client_secret");
        parameters.ShouldNotContainKey("deployment_id");
    }

    [Fact]
    public async Task Token_Request_Contains_Deployment_Id_When_Configured()
    {
        // Arrange
        var (_, parameters) = InterceptTokenExchange();

        void ConfigureServices(IServiceCollection services)
        {
            services.PostConfigureAll<EpicGamesAuthenticationOptions>(options => options.DeploymentId = "my-deployment-id");
        }

        using var server = CreateTestServer(ConfigureServices);

        // Act
        await AuthenticateUserAsync(server);

        // Assert
        parameters.ShouldContainKeyAndValue("deployment_id", "my-deployment-id");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task BuildChallengeUrl_Generates_Correct_Url(bool usePkce)
    {
        // Arrange
        var options = new EpicGamesAuthenticationOptions()
        {
            UsePkce = usePkce,
        };

        options.Scope.Add(Scopes.Country);

        var redirectUrl = "https://my-site.local/signin-epicgames";

        // Act
        Uri actual = await BuildChallengeUriAsync(
            options,
            redirectUrl,
            (options, loggerFactory, encoder) => new EpicGamesAuthenticationHandler(options, loggerFactory, encoder));

        // Assert
        actual.ShouldNotBeNull();
        actual.ToString().ShouldStartWith("https://www.epicgames.com/id/authorize?");

        var query = QueryHelpers.ParseQuery(actual.Query);

        query.ShouldContainKey("state");
        query.ShouldContainKeyAndValue("client_id", options.ClientId);
        query.ShouldContainKeyAndValue("redirect_uri", redirectUrl);
        query.ShouldContainKeyAndValue("response_type", "code");
        query.ShouldContainKeyAndValue("scope", "basic_profile country");

        if (usePkce)
        {
            query.ShouldContainKey(OAuthConstants.CodeChallengeKey);
            query.ShouldContainKey(OAuthConstants.CodeChallengeMethodKey);
        }
        else
        {
            query.ShouldNotContainKey(OAuthConstants.CodeChallengeKey);
            query.ShouldNotContainKey(OAuthConstants.CodeChallengeMethodKey);
        }
    }

    private (Dictionary<string, AuthenticationHeaderValue?> Headers, Dictionary<string, StringValues> Parameters) InterceptTokenExchange()
    {
        var headers = new Dictionary<string, AuthenticationHeaderValue?>();
        var parameters = new Dictionary<string, StringValues>();

        Interceptor.Deregister(HttpMethod.Post, new Uri(TokenEndpoint));

        new HttpRequestInterceptionBuilder()
            .ForPost()
            .ForUrl(TokenEndpoint)
            .Responds()
            .WithJsonContent(new
            {
                access_token = "secret-access-token",
                token_type = "bearer",
                expires_in = 7200,
                account_id = "9626f441055349ce8cb7d7d5a483eaa2",
            })
            .WithInterceptionCallback(async request =>
            {
                headers["Authorization"] = request.Headers.Authorization;

                var body = await request.Content!.ReadAsStringAsync();

                foreach (var parameter in QueryHelpers.ParseQuery(body))
                {
                    parameters[parameter.Key] = parameter.Value;
                }
            })
            .RegisterWith(Interceptor);

        return (headers, parameters);
    }
}
