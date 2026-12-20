using TaskManagerApi.DTOs;

namespace TaskManagerApi.Services;

public interface ITaskService
{
    List<TaskItemDto> GetAll();
    TaskItemDto? GetById(int id);
    TaskItemDto Create(CreateTaskDto input);
    bool Update(int id, UpdateTaskDto input);
    bool Delete(int id);
}
