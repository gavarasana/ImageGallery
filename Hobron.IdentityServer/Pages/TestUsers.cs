// Copyright (c) Duende Software. All rights reserved.
// See LICENSE in the project root for license information.

using IdentityModel;
using System.Security.Claims;
using System.Text.Json;
using Duende.IdentityServer;
using Duende.IdentityServer.Test;

namespace Hobron.IdentityServer;

public static class TestUsers
{
    public static List<TestUser> Users
    {
        get
        {
            var emma_address = new
            {
                street_address = "123 Main Street",
               City = "New York",
                ZipCode = "69118",
                State = "NY"

            };


            var david_address = new
            {
                street_address = "345 South Street",
                City = "Aldie",
                ZipCode = "59111",
                State = "VA"

            };

            return new List<TestUser>
            {
                new TestUser
                {
                    SubjectId = "b7539694-97e7-4dfe-84da-b4256e1ff5c7",
                    Username = "emma",
                    Password = "emma_password",
                    Claims =
                    {
                        new Claim(JwtClaimTypes.Name, "Emma Smith"),
                        new Claim(JwtClaimTypes.GivenName, "Emma"),
                        new Claim(JwtClaimTypes.FamilyName, "Smith"),
                        new Claim(JwtClaimTypes.Email, "EmmaeSmith@email.com"),
                        new Claim("role", "Premium"),
                        new Claim(JwtClaimTypes.EmailVerified, "true", ClaimValueTypes.Boolean),
                        new Claim(JwtClaimTypes.WebSite, "http://emma.com"),
                        new Claim(JwtClaimTypes.Address, JsonSerializer.Serialize(emma_address), IdentityServerConstants.ClaimValueTypes.Json)
                    }
                },
                new TestUser
                {
                    SubjectId = "d860efca-22d9-47fd-8249-791ba61b07c7",
                    Username = "david",
                    Password = "david_password",
                    Claims =
                    {
                        new Claim(JwtClaimTypes.Name, "David Smith"),
                        new Claim(JwtClaimTypes.GivenName, "David"),
                        new Claim(JwtClaimTypes.FamilyName, "Smith"),
                        new Claim(JwtClaimTypes.Email, "DavidSmith@email.com"),
                        new Claim("role", "Free"),
                        new Claim(JwtClaimTypes.EmailVerified, "true", ClaimValueTypes.Boolean),

                        new Claim(JwtClaimTypes.WebSite, "http://davidbytes.com"),
                        new Claim(JwtClaimTypes.Address, JsonSerializer.Serialize(david_address), IdentityServerConstants.ClaimValueTypes.Json)
                    }
                }
            };
        }
    }
}