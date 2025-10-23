using Microsoft.EntityFrameworkCore;
using Stock.Models;

namespace Stock.Data;

public class StockDb : DbContext
{
    public StockDb(DbContextOptions<StockDb> options) : base(options) {}
    public DbSet<Product> Products => Set<Product>();
}
