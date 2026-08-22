using Microsoft.AspNetCore.Mvc;
using ToDo.Web.Models;
using ToDo.Web.Repositories;
using ToDo.Web.ViewModels;

namespace ToDo.Web.Controllers
{
    public class HomeController : Controller
    {
        readonly ITodoRepository _repository;

        public HomeController(ITodoRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var todos = _repository.GetAll();

            var vm = new HomeVM
            {
                Todos = todos
            };

            return View(vm);
        }
        [HttpPost]
        public IActionResult Create(HomeVM vm)
        {
            if (string.IsNullOrWhiteSpace(vm.Name))
            {
                return RedirectToAction(nameof(Index));
            }

            var todo = new Todo
            {
                Name = vm.Name,
                IsCompleted = vm.IsCompleted
            };

            _repository.Add(todo);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Update(int id, string name, bool isCompleted)
        {
            _repository.Update(id, name, isCompleted);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            _repository.Remove(id);

            return RedirectToAction(nameof(Index));
        }

    }
}
