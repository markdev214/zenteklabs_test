using AssessmentProductAPI.DatabaseContext;
using AssessmentProductAPI.Models;

namespace AssessmentProductAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ProductService> _logger;

        public ProductService(AppDbContext context, ILogger<ProductService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public Product Add(Product product)
        {
            _logger.LogInformation("Adding product: {ProductName}", product.Name);

            _context.Products.Add(product);
            _context.SaveChanges();

            _logger.LogInformation("Product added successfully with Id: {ProductId}", product.Id);

            return product;
        }

        public List<Product> GetAll()
        {
            _logger.LogInformation("Fetching all products");

            return _context.Products.ToList();
        }

        public List<Product> GetByColour(string colour)
        {
            _logger.LogInformation("Fetching products by colour: {Colour}", colour);

            return _context.Products
                .Where(x => x.Colour == colour)
                .ToList();
        }
    }
}
