using CorrectionTodo.Enums;
using System.ComponentModel.DataAnnotations;

namespace CorrectionTodo.ViewModels.Todo
{
    public class TodoAddVM
    {
        [Required]
        public string Libelle { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public State State { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }
    }
}
