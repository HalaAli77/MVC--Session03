using GymManagementMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagementMVC.Data;

public class GymDbContext : DbContext
{
    public GymDbContext(DbContextOptions<GymDbContext> options)
        : base(options)
    {
    }

    public DbSet<Plan> Plans { get; set; }
}
