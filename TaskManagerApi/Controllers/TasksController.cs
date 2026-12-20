using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.DTOs;
using TaskManagerApi.Services;

namespace TaskManagerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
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

        // GET api/tasks/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var task = _service.GetById(id);
            if (task is null)
                return NotFound();

            return Ok(task);
        }

        // POST api/tasks
        [HttpPost]
        public IActionResult Create(CreateTaskDto input)
        {
            var dto = _service.Create(input);
            return Created($"/api/tasks/{dto.Id}", dto);
        }

        // PUT api/tasks/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateTaskDto input)
        {
            var updated = _service.Update(id, input);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        // DELETE api/tasks/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _service.Delete(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
