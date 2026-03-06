using Microsoft.AspNetCore.Routing.Constraints;
using TasKManagementAPI.DTOs;

namespace TasKManagementAPI.Services
{
    public interface ITaskService
    {
        Task<TaskReasponceDto> CreateTaskAsync(CreateTaskDto createTaskDto, int userId);

        Task<List<TaskReasponceDto>> GetUserTaskAsync(int userId);
        Task<TaskReasponceDto?> GetTaskByIdAsync(int taskId, int userId);
        Task<TaskReasponceDto?> UpdateTaskAsync(int taskId, UpdateTaskDto updateTaskDto, int userId);
        Task<bool> DeleteTaskAsync(int taskId, int userId);

        Task<TaskReasponceDto?> ToggleTaskCompletionAsync(int taskId, int userId); 


    }
}
