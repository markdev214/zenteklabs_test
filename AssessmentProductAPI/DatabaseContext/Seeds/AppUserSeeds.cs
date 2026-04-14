using AssessmentProductAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssessmentProductAPI.DatabaseContext.Seeds
{
    public class AppUserSeeds : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.HasData(
                new AppUser
                {
                    Id = new Guid("11111111-1111-1111-1111-111111111111"),
                    Username = "admin",
                    Password = "123456"
                }
            );
        }
    }
}
