using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Rastro.API.Configuration;
using Rastro.API.Infrastructure.Authentication;
using Rastro.API.Infrastructure.Identity;
using Rastro.API.Shared.Constants;
using Rastro.API.Shared.Interfaces;

namespace Rastro.Tests.Unit;

public sealed class JwtTokenServiceTests
{
    private sealed class FixedDateTimeProvider(DateTime utcNow) : IDateTimeProvider
    {
        public DateTime UtcNow { get; } = utcNow;
    }

    [Fact]
    public void GenerateToken_ShouldIncludeExpectedClaimsAndValidSignature()
    {
        var now = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
        var options = Options.Create(new JwtOptions
        {
            Issuer = "Rastro.Test",
            Audience = "Rastro.TestFrontend",
            Key = "super-secret-test-key-with-at-least-32-chars!!",
            ExpirationMinutes = 60
        });

        var service = new JwtTokenService(options, new FixedDateTimeProvider(now));
        var user = new ApplicationUser
        {
            Id = 42,
            Email = "ana@rastro.org",
            UserName = "ana@rastro.org",
            FullName = "Ana Mendoza"
        };

        var (token, expiresAtUtc) = service.GenerateToken(user, [Roles.Citizen]);

        Assert.Equal(now.AddMinutes(60), expiresAtUtc);
        Assert.False(string.IsNullOrWhiteSpace(token));

        var handler = new JwtSecurityTokenHandler();
        var principal = handler.ValidateToken(token, new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = options.Value.Issuer,
            ValidateAudience = true,
            ValidAudience = options.Value.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Value.Key)),
            ValidateLifetime = false
        }, out _);

        Assert.Equal("42", principal.FindFirstValue(ClaimTypes.NameIdentifier));
        Assert.Equal("ana@rastro.org", principal.FindFirstValue(ClaimTypes.Email));
        Assert.True(principal.IsInRole(Roles.Citizen));
    }
}
