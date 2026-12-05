using Microsoft.EntityFrameworkCore;
using SalesOrder.Api.Models;

namespace SalesOrder.Api.Contexts;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
}
