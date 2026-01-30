using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace TaskManagement.WorkTasks
{
    public interface IWorkTaskAppService : IApplicationService
    {
        Task<WorkTaskDto> GetAsync(Guid id);

        Task<WorkTaskDto> CreateAsync(CreateUpdateWorkTaskDto input);

        Task<WorkTaskDto> UpdateAsync(Guid id, CreateUpdateWorkTaskDto input);

        Task DeleteAsync(Guid id);

        Task ChangeStatusAsync(Guid id, ChangeWorkTaskStatusDto input);
    }
}