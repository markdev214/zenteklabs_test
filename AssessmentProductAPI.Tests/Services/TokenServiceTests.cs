using AssessmentProductAPI.Models;
using AssessmentProductAPI.Services;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace AssessmentProductAPI.Tests.Services
{
    [TestFixture]
    public class TokenServiceTests
    {
        [Test]
        public void CreateToken_ShouldReturnValidJwtToken()
        {
            // Arrange
            var settings = new Dictionary<string, string?>
            {
                { "Jwt:Key", "ThisIsASecretKeyForJwtToken12345" },
                { "Jwt:Issuer", "TestIssuer" },
                { "Jwt:Audience", "TestAudience" }
            };

            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

            var service = new TokenService(configuration);

            var user = new AppUser
            {
                Id = Guid.NewGuid(),
                Username = "admin"
            };

            // Act
            var token = service.CreateToken(user);

            // Assert
            Assert.That(token, Is.Not.Null.And.Not.Empty);

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            Assert.That(jwtToken.Issuer, Is.EqualTo("TestIssuer"));
            Assert.That(jwtToken.Audiences.First(), Is.EqualTo("TestAudience"));

            var usernameClaim = jwtToken.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Name);
            var userIdClaim = jwtToken.Claims.FirstOrDefault(x => x.Type == "UserId");

            Assert.That(usernameClaim, Is.Not.Null);
            Assert.That(usernameClaim!.Value, Is.EqualTo("admin"));

            Assert.That(userIdClaim, Is.Not.Null);
            Assert.That(userIdClaim!.Value, Is.EqualTo(user.Id.ToString()));
        }
    }
}
