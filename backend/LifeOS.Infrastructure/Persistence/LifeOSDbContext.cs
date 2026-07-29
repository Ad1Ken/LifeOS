using Microsoft.EntityFrameworkCore;    
using LifeOS.Domain.Entities;

namespace LifeOS.Infrastructure.Persistence;
public class LifeOSDbContext : DbContext
{
    public LifeOSDbContext(DbContextOptions<LifeOSDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }= null!;
}