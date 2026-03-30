using TaskEntity = WebApplication1.Models.Task;

namespace WebApplication1.Repositories;

public interface ITaskRepository
{
    System.Threading.Tasks.Task<List<TaskEntity>> GetAllAsync();
    System.Threading.Tasks.Task<TaskEntity?> GetByIdAsync(int id);
    System.Threading.Tasks.Task<TaskEntity> AddAsync(TaskEntity task);
    System.Threading.Tasks.Task UpdateAsync(TaskEntity task);
    System.Threading.Tasks.Task DeleteAsync(TaskEntity task);
}
