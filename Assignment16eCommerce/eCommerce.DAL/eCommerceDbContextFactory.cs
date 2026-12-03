using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace eCommerce.DAL;

public sealed class eCommerceDbContextFactory : IDesignTimeDbContextFactory<eCommerceDbContext>
{
    public eCommerceDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<eCommerceDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\mssqllocaldb;Database=eCommerceDb;Trusted_Connection=True;TrustServerCertificate=True");

        return new eCommerceDbContext(optionsBuilder.Options);
    }
}
