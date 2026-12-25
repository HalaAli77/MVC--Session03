using GymManagementMVC.Models;

namespace GymManagementMVC.Repositories;

public interface IPlanRepository
{
    Task<List<Plan>> GetAllAsync();

    Task<Plan?> GetByIdAsync(int id);

    Task AddAsync(Plan plan);

    Task SaveChangesAsync();
}
