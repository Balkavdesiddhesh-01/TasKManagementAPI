using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TasKManagementAPI.DTOs;
using TasKManagementAPI.Extentions;
using TasKManagementAPI.Services;

namespace TasKManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] //this entire controller requires authentication!
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController( ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto createTaskDto)
        {
            try
            {
                // get the current user`s id from the jwt token

                var userId = User.GetUserId();

                // create the task
                var task = await _taskService.CreateTaskAsync(createTaskDto, userId);

                return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, task);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch(Exception ex)
            {
                return StatusCode(500, new { message = "An error accurred while creating the task", detail = ex.Message});
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetUserTask()
        {
           
            try
            {
                //get current user ID from the jwt token
                var userId = User.GetUserId();

                // get all task for the user 
                var tasks = await _taskService.GetUserTaskAsync(userId);

                return Ok(tasks);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error accurred while retrieving the tasks", detail = ex.Message });
            }
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById (int id)
        {
            try
            {
                //get current user ID from the jwt token
                var userId = User.GetUserId();

                // get the task (includes authentication check) 
                var tasks = await _taskService.GetTaskByIdAsync(id, userId);

                if(tasks == null)
                {
                    return NotFound(new { message = "task not found or you dont have permission to access" });
                }

                return Ok(tasks);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error accurred while retrieving the tasks", detail = ex.Message });
            }
        }



    }
}
