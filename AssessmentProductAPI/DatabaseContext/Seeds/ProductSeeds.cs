using AssessmentProductAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssessmentProductAPI.DatabaseContext.Seeds
{
    public class ProductSeeds: IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasData(
                new Product
                {
                    Id = new Guid("20000000-0000-0000-0000-000000000001"),
                    Name = "Red T-Shirt",
                    Colour = "Red",
                    Price = 1200
                },
                new Product
                {
                    Id = new Guid("20000000-0000-0000-0000-000000000002"),
                    Name = "Blue Jeans",
                    Colour = "Blue",
                    Price = 2500
                },
                new Product
                {
                    Id = new Guid("20000000-0000-0000-0000-000000000003"),
                    Name = "Black Shoes",
                    Colour = "Black",
                    Price = 4500
                },
                new Product
                {
                    Id = new Guid("20000000-0000-0000-0000-000000000004"),
                    Name = "White Cap",
                    Colour = "White",
                    Price = 800
                },
                new Product
                {
                    Id = new Guid("20000000-0000-0000-0000-000000000005"),
                    Name = "Green Jacket",
                    Colour = "Green",
                    Price = 5200
                },
                new Product
                {
                    Id = new Guid("20000000-0000-0000-0000-000000000006"),
                    Name = "Yellow Socks",
                    Colour = "Yellow",
                    Price = 300
                },
                new Product
                {
                    Id = new Guid("20000000-0000-0000-0000-000000000007"),
                    Name = "Grey Hoodie",
                    Colour = "Grey",
                    Price = 2800
                },
                new Product
                {
                    Id = new Guid("20000000-0000-0000-0000-000000000008"),
                    Name = "Brown Belt",
                    Colour = "Brown",
                    Price = 950
                },
                new Product
                {
                    Id = new Guid("20000000-0000-0000-0000-000000000009"),
                    Name = "Purple Scarf",
                    Colour = "Purple",
                    Price = 1100
                },
                new Product
                {
                    Id = new Guid("20000000-0000-0000-0000-000000000010"),
                    Name = "Orange Bag",
                    Colour = "Orange",
                    Price = 3400
                }
            );
        }
    }
}
