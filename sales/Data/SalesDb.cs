using Microsoft.EntityFrameworkCore;
using Sales.Models;

namespace Sales.Data;

public class SalesDb : DbContext
{
    public SalesDb(DbContextOptions<SalesDb> options) : base(options) { }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
}
