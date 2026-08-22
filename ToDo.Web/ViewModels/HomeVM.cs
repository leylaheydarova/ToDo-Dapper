using ToDo.Web.Models;

namespace ToDo.Web.ViewModels
{
    public class HomeVM
    {
        public string Name { get; set; }
        public bool IsCompleted { get; set; }
        public List<Todo> Todos { get; set; } = [];
    }
}
