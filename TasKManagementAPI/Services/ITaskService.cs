using TasKManagementAPI.DTOs;

namespace TasKManagementAPI.Services
{
    public interface ITaskService
    {
        Task<TaskReasponceDto> CreateTaskAsync(CreateTaskDto createTaskDto, int userId);

        Task<List<TaskReasponceDto>> GetUserTaskAsync(int userId);
        Task<TaskReasponceDto?> GetTaskByIdAsync(int taskId, int userId);
    }
}
