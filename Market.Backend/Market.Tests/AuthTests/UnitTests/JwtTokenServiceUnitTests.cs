using Market.Domain.Entities.Identity;
using Market.Infrastructure.Common;
using Market.Shared.Options;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;

namespace Market.Tests.AuthTests.UnitTests;

public class JwtTokenServiceUnitTests
{
    /// <summary>Frontend iz tokena čita ove nazive (jwt-payload.dto.ts); s drugim nazivom email bude prazan.</summary>
    [Fact]
    public void AccessToken_HasShortClaimNamesForFrontend()
    {
        var service = new JwtTokenService(
            Options.Create(new JwtOptions
            {
                Key = "UNIT_TESTS_ONLY_KEY_0123456789_ABCDEFGHIJ",
                Issuer = "test",
                Audience = "test",
                AccessTokenMinutes = 5,
                RefreshTokenDays = 1
            }),
            TimeProvider.System);

        var token = service.IssueTokens(new MarketUserEntity { Id = 7, Email = "ana@test.local", IsPatient = true }).AccessToken;
        var claims = new JwtSecurityTokenHandler().ReadJwtToken(token).Claims.ToDictionary(x => x.Type, x => x.Value);

        Assert.Equal("7", claims["sub"]);
        Assert.Equal("ana@test.local", claims["email"]);
        Assert.Equal("true", claims["is_patient"]);
    }
}
