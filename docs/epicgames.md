# Integrating the Epic Games Provider

## Example

```csharp
services.AddAuthentication(options => /* Auth configuration */)
        .AddEpicGames(options =>
        {
            options.ClientId = "my-client-id";
            options.ClientSecret = "my-client-secret";

            // Optionally request the user's country
            options.Scope.Add(EpicGamesAuthenticationConstants.Scopes.Country);
        });
```

The redirect URL configured for your Epic Account Services client must match the
provider's callback path (by default `/signin-epicgames`).

## Required Additional Settings

_None._

## Optional Settings

| Property Name | Property Type | Description | Default Value |
|:--|:--|:--|:--|
| `DeploymentId` | `string?` | The deployment ID to send to the token endpoint. If the deployment is not public, only users who have been entitled to it will be able to sign in. | `null` |

## Claims

| Claim Type | Source | Notes |
|:--|:--|:--|
| `ClaimTypes.NameIdentifier` | `accountId` | The user's Epic Account ID. |
| `ClaimTypes.Name` | `displayName` | |
| `ClaimTypes.Country` | `country` | Only present if the `country` scope is requested and the user consents to it. |
| `urn:epicgames:preferred_language` | `preferredLanguage` | |
