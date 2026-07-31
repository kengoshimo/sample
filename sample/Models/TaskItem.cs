using System;

namespace sample.Models
{
    [Serializable]
    public class TaskItem
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public DateTime? DueDate { get; set; }
        public string Priority { get; set; }
    }
}
