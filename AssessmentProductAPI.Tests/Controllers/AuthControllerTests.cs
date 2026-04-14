using AssessmentProductAPI.Controllers;
using AssessmentProductAPI.Models;
using AssessmentProductAPI.Services;
using AssessmentProductAPI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;

namespace AssessmentProductAPI.Tests.Controllers
{
    [TestFixture]
    public class AuthControllerTests
    {
        private Mock<IUserService> _userServiceMock = null!;
        private Mock<ILogger<AuthController>> _loggerMock = null!;
        private TokenService _tokenService = null!;
        private AuthController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _userServiceMock = new Mock<IUserService>();
            _loggerMock = new Mock<ILogger<AuthController>>();

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "Jwt:Key", "ThisIsASecretKeyForJwtToken12345" },
                    { "Jwt:Issuer", "TestIssuer" },
                    { "Jwt:Audience", "TestAudience" }
                })
                .Build();

            _tokenService = new TokenService(config);

            _controller = new AuthController(
                _tokenService,
                _userServiceMock.Object,
                _loggerMock.Object);
        }

        [Test]
        public void Login_ShouldReturnUnauthorized_WhenCredentialsAreInvalid()
        {
            // Arrange
            var request = new LoginRequest
            {
                Username = "admin",
                Password = "wrong"
            };

            _userServiceMock
                .Setup(x => x.ValidateUser(request.Username, request.Password))
                .Returns((AppUser?)null);

            // Act
            var result = _controller.Login(request);

            // Assert
            Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());

            var unauthorizedResult = result as UnauthorizedObjectResult;
            Assert.That(unauthorizedResult, Is.Not.Null);
            Assert.That(unauthorizedResult!.StatusCode, Is.EqualTo(401));
        }
        [Test]
        public void Login_ShouldReturnOkWithToken_WhenCredentialsAreValid()
        {
            // Arrange
            var user = new AppUser
            {
                Id = Guid.NewGuid(),
                Username = "admin",
                Password = "123456"
            };

            var request = new LoginRequest
            {
                Username = "admin",
                Password = "123456"
            };

            _userServiceMock
                .Setup(x => x.ValidateUser(request.Username, request.Password))
                .Returns(user);

            // Act
            var result = _controller.Login(request);

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());

            var okResult = result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult!.StatusCode, Is.EqualTo(200));
            Assert.That(okResult.Value, Is.Not.Null);

            var tokenProperty = okResult.Value!.GetType().GetProperty("token");
            Assert.That(tokenProperty, Is.Not.Null);

            var tokenValue = tokenProperty!.GetValue(okResult.Value)?.ToString();

            Assert.That(tokenValue, Is.Not.Null.And.Not.Empty);
        }
    }
}
