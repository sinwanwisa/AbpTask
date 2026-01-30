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
        public string? Description { get; private set; }
        public TaskPriority Priority { get; private set; }
        public TaskStatus Status { get; private set; }
        public Guid? AssignedUserId { get; private set; }

        protected WorkTask()
        { }

        public WorkTask(
            Guid id,
            Guid? tenantId,
            string title,
            TaskPriority priority
        ) : base(id)
        {
            TenantId = tenantId;
            SetTitle(title);

            Priority = priority;
            Status = TaskStatus.ToDo;
        }

        // --------------------
        // Business Rules
        // --------------------

        public void SetTitle(string title)
        {
            Title = Check.NotNullOrWhiteSpace(title, nameof(title));
        }

        public void SetDescription(string? description)
        {
            EnsureNotCompleted();
            Description = description;
        }

        public void CompleteTask()
        {
            EnsureNotCompleted();
            Status = TaskStatus.Done;
        }

        public void ChangePriority(TaskPriority newPriority)
        {
            EnsureNotCompleted();
            Priority = newPriority;
        }

        public void AssignUser(Guid userId)
        {
            EnsureNotCompleted();
            AssignedUserId = userId;
        }

        private void EnsureNotCompleted()
        {
            if (Status == TaskStatus.Done)
            {
                throw new BusinessException("TaskManagement:TaskAlreadyCompleted");
            }
        }
    }
}