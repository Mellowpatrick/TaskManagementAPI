using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.models
{
    public class TaskItem
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime DueDate { get; set; }

        // FK to Category
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
