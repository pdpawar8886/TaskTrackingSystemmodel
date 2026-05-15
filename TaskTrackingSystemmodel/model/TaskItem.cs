using System.ComponentModel.DataAnnotations;

namespace TaskTrackingSystemmodel.model
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }

        public string Priority { get; set; }

        public DateTime DueDate { get; set; }
    }
}
