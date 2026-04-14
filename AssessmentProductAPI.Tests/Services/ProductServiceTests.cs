using AssessmentProductAPI.Models;
using AssessmentProductAPI.Services;
using AssessmentProductAPI.Tests.Helper;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssessmentProductAPI.Tests.Services
{
    [TestFixture]
    public class ProductServiceTests
    {
        [Test]
        public void Add_ShouldSaveProductAndReturnIt()
        {
            // Arrange
            using var context = TestDbContextFactory.CreateContext();
            var logger = new NullLogger<ProductService>();
            var service = new ProductService(context, logger);

            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Laptop",
                Colour = "Black",
                Price = 1500
            };

            // Act
            var result = service.Add(product);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Name, Is.EqualTo("Laptop"));
            Assert.That(context.Products.Count(), Is.EqualTo(1));
        }

        [Test]
        public void GetAll_ShouldReturnAllProducts()
        {
            // Arrange
            using var context = TestDbContextFactory.CreateContext();

            context.Products.AddRange(
                new Product { Id = Guid.NewGuid(), Name = "Laptop", Colour = "Black", Price = 1000 },
                new Product { Id = Guid.NewGuid(), Name = "Mouse", Colour = "White", Price = 50 }
            );
            context.SaveChanges();

            var logger = new NullLogger<ProductService>();
            var service = new ProductService(context, logger);

            // Act
            var result = service.GetAll();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(2));
        }

        [Test]
        public void GetByColour_ShouldReturnOnlyMatchingProducts()
        {
            // Arrange
            using var context = TestDbContextFactory.CreateContext();

            context.Products.AddRange(
                new Product { Id = Guid.NewGuid(), Name = "Laptop", Colour = "Black", Price = 1000 },
                new Product { Id = Guid.NewGuid(), Name = "Mouse", Colour = "White", Price = 50 },
                new Product { Id = Guid.NewGuid(), Name = "Keyboard", Colour = "Black", Price = 80 }
            );
            context.SaveChanges();

            var logger = new NullLogger<ProductService>();
            var service = new ProductService(context, logger);

            // Act
            var result = service.GetByColour("Black");

            // Assert
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result.All(x => x.Colour == "Black"), Is.True);
        }

        [Test]
        public void GetByColour_ShouldReturnEmptyList_WhenNoMatchFound()
        {
            // Arrange
            using var context = TestDbContextFactory.CreateContext();

            context.Products.Add(
                new Product { Id = Guid.NewGuid(), Name = "Laptop", Colour = "Black", Price = 1000 }
            );
            context.SaveChanges();

            var logger = new NullLogger<ProductService>();
            var service = new ProductService(context, logger);

            // Act
            var result = service.GetByColour("Red");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(0));
        }
    }
}
