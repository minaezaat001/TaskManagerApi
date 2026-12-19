using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;

namespace TaskManagerApi.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public List<TaskItemDto> GetAll()
    {
        return _context.Tasks
            .ToList()
            .Select(MapToDto)
            .ToList();
    }

    public TaskItemDto Create(CreateTaskDto input)
    {
        var task = new TaskItem
        {
            Title = input.Title,
            Description = input.Description,
            Priority = input.Priority,
            DueDate = input.DueDate
        };

        _context.Tasks.Add(task);
        _context.SaveChanges();

        return MapToDto(task);
    }

    private TaskItemDto MapToDto(TaskItem task)
    {
        return new TaskItemDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            DueDate = task.DueDate,
            CreatedAt = task.CreatedAt
        };
    }
}