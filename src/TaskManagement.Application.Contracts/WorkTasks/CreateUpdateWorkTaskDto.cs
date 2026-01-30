using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TaskManagement.WorkTasks
{
    public class CreateUpdateWorkTaskDto
    {
        [Required]
        [StringLength(128)]
        public string Title { get; set; } = default!;

        [StringLength(1024)]
        public string? Description { get; set; }

        [Required]
        public TaskPriority Priority { get; set; }

        [Required]
        public TaskStatus Status { get; set; }

        public Guid? AssignedUserId { get; set; }
    }
}