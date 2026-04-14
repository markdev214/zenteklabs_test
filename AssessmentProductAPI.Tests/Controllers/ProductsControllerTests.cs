using AssessmentProductAPI.Controllers;
using AssessmentProductAPI.Models;
using AssessmentProductAPI.Services;
using AssessmentProductAPI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace AssessmentProductAPI.Tests.Controllers
{
    [TestFixture]
    public class ProductsControllerTests
    {
        private Mock<IProductService> _productServiceMock = null!;
        private ProductsController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _productServiceMock = new Mock<IProductService>();
            _controller = new ProductsController(_productServiceMock.Object);
        }

        [Test]
        public void CreateProduct_ShouldReturnBadRequest_WhenModelStateIsInvalid()
        {
            // Arrange
            var request = new ProductCreateRequest
            {
                Name = "",
                Colour = "Black",
                Price = 100
            };

            _controller.ModelState.AddModelError("Name", "Name is required");

            // Act
            var result = _controller.CreateProduct(request);

            // Assert
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public void CreateProduct_ShouldReturnCreatedAtAction_WhenRequestIsValid()
        {
            // Arrange
            var request = new ProductCreateRequest
            {
                Name = "Laptop",
                Colour = "Black",
                Price = 1500
            };

            _productServiceMock
                .Setup(x => x.Add(It.IsAny<Product>()))
                .Returns((Product p) => p);

            // Act
            var result = _controller.CreateProduct(request);

            // Assert
            Assert.That(result, Is.InstanceOf<CreatedAtActionResult>());

            var createdResult = result as CreatedAtActionResult;
            Assert.That(createdResult!.StatusCode, Is.EqualTo(201));
            Assert.That(createdResult.ActionName, Is.EqualTo(nameof(ProductsController.GetAllProducts)));

            var createdProduct = createdResult.Value as Product;
            Assert.That(createdProduct, Is.Not.Null);
            Assert.That(createdProduct!.Name, Is.EqualTo("Laptop"));
            Assert.That(createdProduct.Colour, Is.EqualTo("Black"));
            Assert.That(createdProduct.Price, Is.EqualTo(1500));
        }

        [Test]
        public void GetAllProducts_ShouldReturnOk_WithProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Id = Guid.NewGuid(), Name = "Laptop", Colour = "Black", Price = 1000 },
                new Product { Id = Guid.NewGuid(), Name = "Mouse", Colour = "White", Price = 50 }
            };

            _productServiceMock
                .Setup(x => x.GetAll())
                .Returns(products);

            // Act
            var result = _controller.GetAllProducts();

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());

            var okResult = result as OkObjectResult;
            Assert.That(okResult!.StatusCode, Is.EqualTo(200));

            var returnedProducts = okResult.Value as List<Product>;
            Assert.That(returnedProducts, Is.Not.Null);
            Assert.That(returnedProducts!.Count, Is.EqualTo(2));
        }

        [Test]
        public void GetProductsByColour_ShouldReturnOk_WithFilteredProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Id = Guid.NewGuid(), Name = "Laptop", Colour = "Black", Price = 1000 },
                new Product { Id = Guid.NewGuid(), Name = "Keyboard", Colour = "Black", Price = 100 }
            };

            _productServiceMock
                .Setup(x => x.GetByColour("Black"))
                .Returns(products);

            // Act
            var result = _controller.GetProductsByColour("Black");

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());

            var okResult = result as OkObjectResult;
            Assert.That(okResult!.StatusCode, Is.EqualTo(200));

            var returnedProducts = okResult.Value as List<Product>;
            Assert.That(returnedProducts, Is.Not.Null);
            Assert.That(returnedProducts!.Count, Is.EqualTo(2));
            Assert.That(returnedProducts.All(x => x.Colour == "Black"), Is.True);
        }

        [Test]
        public void GetProductsByColour_ShouldReturnBadRequest_WhenColourIsEmpty()
        {
            // This test requires your controller to have the empty-colour check added.

            // Act
            var result = _controller.GetProductsByColour("");

            // Assert
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }
    }
}
