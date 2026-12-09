using Microsoft.EntityFrameworkCore;

namespace Mapping;

public class AplicationDb : DbContext
{
    public AplicationDb(DbContextOptions<AplicationDb> options) : base(options)
    {
    }

    public DbSet<DbOrder> Orders { get; set; }
}