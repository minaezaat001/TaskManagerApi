using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.DTOs;
using TaskManagerApi.Services;

namespace TaskManagerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _service;

        public TasksController(ITaskService service)
        {
            _service = service;
        }

        // GET api/tasks
        [HttpGet]
        public IActionResult GetAll()
        {
            var tasks = _service.GetAll();
            return Ok(tasks);
        }

        // POST api/tasks
        [HttpPost]
        public IActionResult Create(CreateTaskDto input)
        {
            var dto = _service.Create(input);
            return Created($"/api/tasks/{dto.Id}", dto);
        }
    }
}


