using System.ComponentModel.DataAnnotations;

namespace WebApplication5.Models
{
    public class TodoTask
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        [StringLength(100, ErrorMessage = "Название не может быть длиннее 100 символов")]
        public string Title { get; set; }

        [StringLength(500, ErrorMessage = "Описание не может быть длиннее 500 символов")]
        public string Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
