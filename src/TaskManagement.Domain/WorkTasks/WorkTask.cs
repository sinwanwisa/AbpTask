using System;
using Volo.Abp; 
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace TaskManagement.WorkTasks
{
    public class WorkTask : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; private set; }
        public string Title { get; private set; } = default!;
        public string Description { get; private set; } = default!;
        public TaskPriority Priority { get; private set; }
        public TaskStatus Status { get; private set; }
        public Guid? AssignedUserId { get; private set; }

        protected WorkTask() { }

        public WorkTask(
            Guid id,
            string title,
            TaskPriority priority) : base(id)
        {
            SetTitle(title);
            Priority = priority;
            Status = TaskStatus.ToDo;
        }

        public void SetTitle(string title)
        {
            Title = Check.NotNullOrWhiteSpace(title, nameof(title));
        }

        public void SetDescription(string description)
        {
            Description = description;
        }

        public void AssignUser(Guid userId)
        {
            AssignedUserId = userId;
            if (Status == TaskStatus.ToDo)
            {
                Status = TaskStatus.InProgress;
            }
        }

        public void CompleteTask()
        {
            Status = TaskStatus.Done; 
        }
    }
}