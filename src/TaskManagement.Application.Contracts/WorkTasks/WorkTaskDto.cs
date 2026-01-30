using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace TaskManagement.WorkTasks
{
    public class WorkTaskDto : FullAuditedEntityDto<Guid>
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