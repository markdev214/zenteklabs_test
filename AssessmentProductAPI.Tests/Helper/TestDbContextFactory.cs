using AssessmentProductAPI.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace AssessmentProductAPI.Tests.Helper
{
    public static class TestDbContextFactory
    {
        public static AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }
    }
}
