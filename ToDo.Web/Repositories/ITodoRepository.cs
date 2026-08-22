using ToDo.Web.Models;

namespace ToDo.Web.Repositories
{
    public interface ITodoRepository
    {
        bool Add(Todo todo);
        bool Remove(int id);
        bool Update(int id, string newName, bool isCompleted);
        Todo GetById(int id);
        List<Todo> GetAll();
    }
}
