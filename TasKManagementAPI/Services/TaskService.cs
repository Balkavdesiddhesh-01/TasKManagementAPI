using Microsoft.EntityFrameworkCore;
using TasKManagementAPI.Data;
using TasKManagementAPI.DTOs;
using TasKManagementAPI.Models;

namespace TasKManagementAPI.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TaskReasponceDto> CreateTaskAsync(CreateTaskDto createTaskDto, int userId)
        {
            // create new task entity 
            var task = new TaskItem
            {
                Ttile = createTaskDto.Title,
                Description = createTaskDto.description,
                Priority = createTaskDto.priority,
                DueDate = createTaskDto.DueDate,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow,
                UserId = userId // Associate with current user
            };

            // Add to Database
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return new TaskReasponceDto
            {
                Id = task.Id,
                Title = task.Ttile,
                Description = task.Description,
                Priority = task.Priority,
                DueDate = task.DueDate,
                CreatedAt = task.CreatedAt,
                UserId = task.UserId

            };

        }


        public async Task<List<TaskReasponceDto>> GetUserTaskAsync(int userId)
        {

            // get all tasks for this user, order by creation date(newest first)
            var tasks = await _context.Tasks
                    .Where(t => t.UserId == userId)
                    .OrderByDescending(t => t.CreatedAt)
                    .Select(t => new TaskReasponceDto
                    {
                        Id = t.Id,
                        Title = t.Ttile,
                        Description = t.Description,
                        IsComplete = t.IsCompleted,
                        Priority = t.Priority,
                        DueDate = t.DueDate,
                        CreatedAt = t.CreatedAt,
                        UserId = userId

                    })
                    .ToListAsync();

            return tasks;
        }

        public async Task<TaskReasponceDto?> GetTaskByIdAsync(int taskId, int userId)
        {
            // find task by ID and ensure it belong to the user 
            var task = await _context.Tasks
                .Where(t => t.Id == taskId && t.UserId == userId)
                .Select(t => new TaskReasponceDto
                {
                    Id = t.Id,
                    Title = t.Ttile,
                    Description = t.Description,
                    IsComplete = t.IsCompleted,
                    Priority = t.Priority,
                    DueDate = t.DueDate,
                    CreatedAt = t.CreatedAt,
                    UserId = t.UserId

                })
                .FirstOrDefaultAsync();

            return task;
        }







    }
}
