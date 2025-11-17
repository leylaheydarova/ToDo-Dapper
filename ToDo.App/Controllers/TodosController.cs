using Microsoft.AspNetCore.Mvc;
using ToDo.App.Models;
using ToDo.App.Repositories;

namespace ToDo.App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodosController : ControllerBase
    {
        readonly ITodoRepository _repository;

        public TodosController(ITodoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _repository.GetAll();
            return Ok(data);
        }

        [HttpPost]
        public IActionResult Create(string name, bool isCompleted)
        {
            var todo = new Todo { Name = name, isCompleted = isCompleted };
            var result = _repository.Add(todo);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetSingle([FromRoute] int id)
        {
            var data = _repository.GetById(id);
            return Ok(data);
        }

        [HttpDelete("{id}")]
        public IActionResult Remove([FromRoute] int id)
        {
            var result = _repository.Remove(id);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public IActionResult Update([FromRoute] int id, string newName, bool isCompleted)
        {
            var result = _repository.Update(id, newName, isCompleted);
            return Ok(result);
        }
    }
}
