using AssessmentProductAPI.Models;
using AssessmentProductAPI.Services;
using AssessmentProductAPI.Tests.Helper;
using Microsoft.Extensions.Logging.Abstractions;

namespace AssessmentProductAPI.Tests.Services
{
    [TestFixture]
    public class UserServiceTests
    {
        [Test]
        public void ValidateUser_ShouldReturnUser_WhenCredentialsAreValid()
        {
            // Arrange
            using var context = TestDbContextFactory.CreateContext();

            var user = new AppUser
            {
                Id = Guid.NewGuid(),
                Username = "admin",
                Password = "123456"
            };

            context.AppUsers.Add(user);
            context.SaveChanges();

            var logger = new NullLogger<UserService>();
            var service = new UserService(context, logger);

            // Act
            var result = service.ValidateUser("admin", "123456");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Username, Is.EqualTo("admin"));
        }

        [Test]
        public void ValidateUser_ShouldReturnNull_WhenUsernameIsInvalid()
        {
            // Arrange
            using var context = TestDbContextFactory.CreateContext();

            context.AppUsers.Add(new AppUser
            {
                Id = Guid.NewGuid(),
                Username = "admin",
                Password = "123456"
            });
            context.SaveChanges();

            var logger = new NullLogger<UserService>();
            var service = new UserService(context, logger);

            // Act
            var result = service.ValidateUser("wronguser", "123456");

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void ValidateUser_ShouldReturnNull_WhenPasswordIsInvalid()
        {
            // Arrange
            using var context = TestDbContextFactory.CreateContext();

            context.AppUsers.Add(new AppUser
            {
                Id = Guid.NewGuid(),
                Username = "admin",
                Password = "123456"
            });
            context.SaveChanges();

            var logger = new NullLogger<UserService>();
            var service = new UserService(context, logger);

            // Act
            var result = service.ValidateUser("admin", "wrongpassword");

            // Assert
            Assert.That(result, Is.Null);
        }
    }
}
