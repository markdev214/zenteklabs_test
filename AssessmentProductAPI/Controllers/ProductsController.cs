using AssessmentProductAPI.Models;
using AssessmentProductAPI.Services;
using AssessmentProductAPI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssessmentProductAPI.Controllers
{
    /// <summary>
    /// Provides secured endpoints for managing products.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        /// <summary>
        /// Creates a new product.
        /// </summary>
        /// <param name="request">Product information required to create a new product.</param>
        /// <returns>Returns the created product.</returns>
        /// <response code="201">Product created successfully.</response>
        /// <response code="400">Invalid request data.</response>
        /// <response code="401">Unauthorized. A valid token is required.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost]
        [ProducesResponseType(typeof(Product), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CreateProduct([FromBody] ProductCreateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = new Product
            {
                Id =Guid.NewGuid(),
                Name = request.Name,
                Colour = request.Colour,
                Price = request.Price
            };

            var createdProduct = _productService.Add(product);

            return CreatedAtAction(nameof(GetAllProducts), new { id = createdProduct.Id }, createdProduct);
        }

        /// <summary>
        /// Returns all products.
        /// </summary>
        /// <returns>Returns a list of all available products.</returns>
        /// <response code="200">Products retrieved successfully.</response>
        /// <response code="401">Unauthorized. A valid token is required.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Product>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public IActionResult GetAllProducts()
        {
            var products = _productService.GetAll();
            return Ok(products);
        }

        /// <summary>
        /// Returns products filtered by colour.
        /// </summary>
        /// <param name="colour">The colour value used to filter products.</param>
        /// <returns>Returns a list of products matching the given colour.</returns>
        /// <response code="200">Products retrieved successfully.</response>
        /// <response code="400">Colour value is required.</response>
        /// <response code="401">Unauthorized. A valid token is required.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet("by-colour/{colour}")]
        [ProducesResponseType(typeof(IEnumerable<Product>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetProductsByColour(string colour)
        {
            if (string.IsNullOrWhiteSpace(colour))
            {
                return BadRequest(new { message = "Colour is required." });
            }

            var products = _productService.GetByColour(colour);
            return Ok(products);
        }
    }
}
