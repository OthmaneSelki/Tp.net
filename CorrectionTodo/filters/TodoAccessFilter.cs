using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;
using CorrectionTodo.Models;

namespace CorrectionTodo.Filters
{
    public class TodoAccessFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;

            string json = session.GetString("todos");

            // Si la session n'a pas de todos → redirection vers Add
            if (string.IsNullOrEmpty(json))
            {
                context.Result = new RedirectToActionResult("Add", "Todos", null);
                return;
            }

            var todos = JsonSerializer.Deserialize<List<Todo>>(json);

            if (todos == null || todos.Count == 0)
            {
                context.Result = new RedirectToActionResult("Add", "Todos", null);
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}
