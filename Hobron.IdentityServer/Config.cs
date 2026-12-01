using Duende.IdentityServer;
using Duende.IdentityServer.Models;
using IdentityModel;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Hobron.IdentityServer;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
            new IdentityResources.Email(),
            new IdentityResource("roles","Your roles", new List<string> { "role" }),
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
            { new ApiScope("imagegallery.fullaccess","Image Gallery Full access"),
                new ApiScope("imagegallery.readAccess","Read access"),
                new ApiScope("musicapi.fullaccess","Full access to Music Catalog")
            };

    public static IEnumerable<ApiResource> ApiResources =>
        new ApiResource[]
            { new ApiResource ("imagegalleryapi", "Image Gallery API", ["role", IdentityServerConstants.StandardScopes.Email])
            {
               Scopes = { "imagegallery.fullaccess", "imagegallery.readaccess" }

            },
                new ApiResource("musiccatalogapi","Full access to Music Catalog")
                {
                    Scopes = { "musicapi.fullaccess"}
                },
                new ApiResource ("customerApi", "Customer API")
                {
                    Scopes = { "customerApi.readAccess", "imagegallery.fullaccess" }
                },
                 new ApiResource ("practiceApi", "Practice API")
                 {
                    Scopes = { "identifi.Pratice"}
                }

            };

    public static IEnumerable<Client> Clients =>
        new Client[]
            {
                new Client // MVC application
                {
                ClientId = "ImageGalleryClient",
                ClientSecrets = { new Secret("imagesecret".Sha256()) },
                ClientName = "Image Gallery Web Application",
                AllowedGrantTypes = GrantTypes.Code,
                //AlwaysIncludeUserClaimsInIdToken = true,
                AllowedScopes = {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                    IdentityServerConstants.StandardScopes.Email,
                    "roles",
                    "imagegallery.fullaccess"
                },
                RequireConsent = true,
                RedirectUris = new List<string>
                {
                    "https://localhost:7184/signin-oidc"
                },
                PostLogoutRedirectUris = new List<string>
                {
                    "https://localhost:7184/signout-callback-oidc"
                },

                },
                new Client // Blazor application
                {
                    ClientId = "MusicBlazorClient",
                    ClientName = "Music Gallery Blazor WebAssembly",
                    AllowedGrantTypes = GrantTypes.Code,
                    ClientSecrets = { new Secret("musicsecret".Sha256()) },
                    RequirePkce = true,
                    RequireConsent = false,
                 RedirectUris = new List<string>
                {
                    "https://localhost:7185/signin-oidc"
                },
                PostLogoutRedirectUris = new List<string>
                {
                    "https://localhost:7185/signout-callback-oidc"
                },
                    AllowedScopes =
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        IdentityServerConstants.StandardScopes.Email,
                        "roles",
                        "musicapi.fullaccess"
                    }
                },
            };
}