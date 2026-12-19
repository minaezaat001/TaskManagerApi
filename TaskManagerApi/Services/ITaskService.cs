using TaskManagerApi.DTOs;

namespace TaskManagerApi.Services;

public interface ITaskService
{
    List<TaskItemDto> GetAll();
    TaskItemDto Create(CreateTaskDto input);
}