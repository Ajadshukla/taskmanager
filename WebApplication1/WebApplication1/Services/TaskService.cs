using WebApplication1.DTOs;
using WebApplication1.Repositories;
using TaskEntity = WebApplication1.Models.Task;

namespace WebApplication1.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<IEnumerable<TaskDto>> GetAllAsync()
    {
        var tasks = await _taskRepository.GetAllAsync();
        return tasks.Select(MapToDto);
    }

    public async Task<TaskDto?> GetByIdAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        return task is null ? null : MapToDto(task);
    }

    public async Task<TaskDto> CreateAsync(CreateTaskDto dto)
    {
        var now = DateTime.UtcNow;

        var task = new TaskEntity
        {
            Title = dto.Title.Trim(),
            Description = dto.Description,
            IsCompleted = dto.IsCompleted ?? false,
            CreatedAt = now,
            UpdatedAt = now
        };

        var createdTask = await _taskRepository.AddAsync(task);
        return MapToDto(createdTask);
    }

    public async Task<bool> UpdateAsync(int id, UpdateTaskDto dto)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null)
        {
            return false;
        }

        task.Title = dto.Title.Trim();
        task.Description = dto.Description;
        task.IsCompleted = dto.IsCompleted;
        task.UpdatedAt = DateTime.UtcNow;

        await _taskRepository.UpdateAsync(task);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null)
        {
            return false;
        }

        await _taskRepository.DeleteAsync(task);
        return true;
    }

    private static TaskDto MapToDto(TaskEntity task)
    {
        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            IsCompleted = task.IsCompleted ?? false,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}
