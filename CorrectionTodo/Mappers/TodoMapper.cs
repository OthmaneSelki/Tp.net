using CorrectionTodo.Models;
using CorrectionTodo.ViewModels.Todo;

namespace CorrectionTodo.Mappers
{
    public class TodoMapper
    {
        public Todo GetTodoFromTodoAddVM(TodoAddVM vm)
        {
            Todo todo = new Todo();
            todo.Libelle = vm.Libelle;
            todo.Description = vm.Description;
            todo.DateLimite = vm.DateLimite;
            todo.State = vm.State;

            return todo;
        }
    }
}
