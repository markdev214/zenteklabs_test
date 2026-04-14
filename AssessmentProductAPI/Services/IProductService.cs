using AssessmentProductAPI.Models;

namespace AssessmentProductAPI.Services
{
    public interface IProductService
    {
        Product Add(Product product);
        List<Product> GetAll();
        List<Product> GetByColour(string colour);
    }
}
