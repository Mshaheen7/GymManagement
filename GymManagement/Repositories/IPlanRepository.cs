using GymManagement.Models;

namespace GymManagement.Repositories
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync();
        Task<Plan?> GetByIdAsync(int id);
        Task<int> UpdateAsync(Plan plan);
    }
}