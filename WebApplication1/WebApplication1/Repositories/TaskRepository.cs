using Microsoft.EntityFrameworkCore;
using TaskEntity = WebApplication1.Models.Task;

namespace WebApplication1.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly WebApplication1.Models.TaskManagerDbContext _dbContext;

    public TaskRepository(WebApplication1.Models.TaskManagerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async System.Threading.Tasks.Task<List<TaskEntity>> GetAllAsync()
    {
        return await _dbContext.Tasks
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async System.Threading.Tasks.Task<TaskEntity?> GetByIdAsync(int id)
    {
        return await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async System.Threading.Tasks.Task<TaskEntity> AddAsync(TaskEntity task)
    {
        _dbContext.Tasks.Add(task);
        await _dbContext.SaveChangesAsync();
        return task;
    }

    public async System.Threading.Tasks.Task UpdateAsync(TaskEntity task)
    {
        _dbContext.Tasks.Update(task);
        await _dbContext.SaveChangesAsync();
    }

    public async System.Threading.Tasks.Task DeleteAsync(TaskEntity task)
    {
        _dbContext.Tasks.Remove(task);
        await _dbContext.SaveChangesAsync();
    }
}
