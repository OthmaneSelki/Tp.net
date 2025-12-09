using CorrectionTodo.Enums;

namespace CorrectionTodo.ViewModels.Todo
{
    public class TodoEditVM
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public string Description { get; set; }
        public State State { get; set; }
        public DateTime DateLimite { get; set; }
    }
}
