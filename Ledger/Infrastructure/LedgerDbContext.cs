using Microsoft.EntityFrameworkCore;

namespace Paybridge.Ledger;

public class LedgerDbContext : DbContext
{
    public LedgerDbContext(DbContextOptions<LedgerDbContext> options) : base(options)
    {
        // DbContext's constructor uses reflection to parse through this class
        // and find any DbSet<T> properties and fill them.
    }

    public DbSet<TestModel> TestModelData { get; set; }
}