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

        public async Task<TaskReasponceDto?> UpdateTaskAsync(int taskId, UpdateTaskDto updateTaskDto, int userId)
        {
            // find the task and verify the owership

            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

            if (task == null)
            {
                return null; // task not found or user does not own it
            }

            // update only the field that were provided (not null)
            if (updateTaskDto.Title != null)
            {
                task.Ttile = updateTaskDto.Title;
            }

            if (updateTaskDto.Description != null)
            {
                task.Description = updateTaskDto.Description;
            }

            if (updateTaskDto.IsCompleted.HasValue)
            {
                task.IsCompleted = updateTaskDto.IsCompleted.Value;
            }

            if (updateTaskDto.Priority.HasValue)
            {
                task.Priority = updateTaskDto.Priority.Value;
            }

            if (updateTaskDto.Created.HasValue)
            {
                task.CreatedAt = updateTaskDto.Created.Value;
            }

            // save changes 
            await _context.SaveChangesAsync();

            // return updated task
            return new TaskReasponceDto
            {
                Id = task.Id,
                Title = task.Ttile,
                Description = task.Description,
                IsComplete = task.IsCompleted,
                Priority = task.Priority,
                DueDate = task.DueDate,
                CreatedAt = task.CreatedAt,
                UserId = task.UserId,
            };

        }

        public async Task<bool> DeleteTaskAsync(int taskId, int userId)
        {
            // find the task and verify owenership
            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

            if(task == null)
            {
                return false; //task not found or user does not own it
            }

            //remove the task 

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<TaskReasponceDto?> ToggleTaskCompletionAsync(int taskId, int userId)
        {
            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

            if(task == null)
            {
                return null;
            }

            // toggle the completion status
            task.IsCompleted = !task.IsCompleted;

            // save changes 
            await _context.SaveChangesAsync();

            //return updated task

            return new TaskReasponceDto
            {
                Id = task.Id,
                Title = task.Ttile,
                Description = task.Description,
                IsComplete = task.IsCompleted,
                Priority = task.Priority,
                DueDate = task.DueDate,
                CreatedAt = task.CreatedAt,
                UserId = task.UserId,
            };
        }









    }
}
