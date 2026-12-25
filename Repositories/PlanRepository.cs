using GymManagementMVC.Data;
using GymManagementMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagementMVC.Repositories;

public class PlanRepository : IPlanRepository
{
    private readonly GymDbContext _dbContext;

    public PlanRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Plan>> GetAllAsync()
    {
        return await _dbContext.Plans.ToListAsync();
    }

    public async Task<Plan?> GetByIdAsync(int id)
    {
        return await _dbContext.Plans.FindAsync(id);
    }

    public async Task AddAsync(Plan plan)
    {
        await _dbContext.Plans.AddAsync(plan);
    }

    public async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }
}
