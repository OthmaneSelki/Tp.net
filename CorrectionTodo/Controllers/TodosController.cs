using CorrectionTodo.Mappers;
using CorrectionTodo.Models;
using CorrectionTodo.ViewModels.Todo;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using CorrectionTodo.Filters;

namespace CorrectionTodo.Controllers
{
    public class TodosController : Controller
    {
        private List<Todo> GetTodos()
        {
            string json = HttpContext.Session.GetString("todos");
            if (json == null) return new List<Todo>();
            return JsonSerializer.Deserialize<List<Todo>>(json);
        }

        private void SaveTodos(List<Todo> todos)
        {
            HttpContext.Session.SetString("todos", JsonSerializer.Serialize(todos));
        }

        [TodoAccessFilter]
        public IActionResult Index()
        {
            var todos = GetTodos();
            return View(todos);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var todos = GetTodos();

            TodoMapper mapper = new TodoMapper();
            Todo todo = mapper.GetTodoFromTodoAddVM(vm);

            todos.Add(todo);
            SaveTodos(todos);

            return RedirectToAction(nameof(Index));
        }

        // -----------------------------
        //         DELETE
        // -----------------------------
        public IActionResult Delete(int id)
        {
            var todos = GetTodos();

            if (id < 0 || id >= todos.Count) return NotFound();

            todos.RemoveAt(id);
            SaveTodos(todos);

            return RedirectToAction(nameof(Index));
        }

        // -----------------------------
        //          EDIT (GET)
        // -----------------------------
        public IActionResult Edit(int id)
        {
            var todos = GetTodos();
            if (id < 0 || id >= todos.Count) return NotFound();

            var todo = todos[id];

            var vm = new TodoEditVM
            {
                Id = id,
                Libelle = todo.Libelle,
                Description = todo.Description,
                State = todo.State,
                DateLimite = todo.DateLimite
            };

            return View(vm);
        }

        // -----------------------------
        //          EDIT (POST)
        // -----------------------------
        [HttpPost]
        public IActionResult Edit(TodoEditVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var todos = GetTodos();

            if (vm.Id < 0 || vm.Id >= todos.Count) return NotFound();

            var todo = todos[vm.Id];
            todo.Libelle = vm.Libelle;
            todo.Description = vm.Description;
            todo.State = vm.State;
            todo.DateLimite = vm.DateLimite;

            SaveTodos(todos);

            return RedirectToAction(nameof(Index));
        }
    }
}
