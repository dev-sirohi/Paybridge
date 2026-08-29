using Microsoft.EntityFrameworkCore;

namespace Paybridge.Ledger;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        // DbContext's constructor uses reflection to parse through this class
        // and find any DbSet<T> properties and fill them.
    }

    public DbSet<TestModel> TestModelData { get; set; }
}