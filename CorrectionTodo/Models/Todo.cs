using CorrectionTodo.Enums;
using CorrectionTodo.ViewModels.Todo;
using Microsoft.Build.Execution;

namespace CorrectionTodo.Models
{
    public class Todo
    {
        public string Libelle { get; set; }
        public string Description { get; set; }
        public State State { get; set; }
        public DateTime DateLimite { get; set; }


    }
}
