using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagement.Permissions;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TaskManagement.WorkTasks;

[Authorize(TaskManagementPermissions.WorkTasks.Default)]
public class WorkTaskAppService : ApplicationService, IWorkTaskAppService
{
    private readonly IRepository<WorkTask, Guid> _workTaskRepository;

    public WorkTaskAppService(IRepository<WorkTask, Guid> workTaskRepository)
    {
        _workTaskRepository = workTaskRepository;
    }

    [Authorize(TaskManagementPermissions.WorkTasks.View)]
    public async Task<WorkTaskDto> GetAsync(Guid id)
    {
        var task = await _workTaskRepository.GetAsync(id);
        return ObjectMapper.Map<WorkTask, WorkTaskDto>(task);
    }

    [Authorize(TaskManagementPermissions.WorkTasks.Create)]
    public async Task<WorkTaskDto> CreateAsync(CreateUpdateWorkTaskDto input)
    {
        var task = new WorkTask(
            GuidGenerator.Create(),
            CurrentTenant.Id,
            input.Title,
            input.Priority
        );

        if (!input.Description.IsNullOrWhiteSpace())
        {
            task.SetDescription(input.Description);
        }

        await _workTaskRepository.InsertAsync(task, autoSave: true);

        return ObjectMapper.Map<WorkTask, WorkTaskDto>(task);
    }

    [Authorize(TaskManagementPermissions.WorkTasks.Edit)]
    public async Task<WorkTaskDto> UpdateAsync(Guid id, CreateUpdateWorkTaskDto input)
    {
        var task = await _workTaskRepository.GetAsync(id);

        task.SetTitle(input.Title);
        task.ChangePriority(input.Priority);

        if (input.Description != null)
        {
            task.SetDescription(input.Description);
        }

        await _workTaskRepository.UpdateAsync(task);
        return ObjectMapper.Map<WorkTask, WorkTaskDto>(task);
    }

    [Authorize(TaskManagementPermissions.WorkTasks.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _workTaskRepository.DeleteAsync(id);
    }

    [Authorize(TaskManagementPermissions.WorkTasks.ChangeStatus)]
    public async Task ChangeStatusAsync(Guid id, ChangeWorkTaskStatusDto input)
    {
        var task = await _workTaskRepository.GetAsync(id);

        if (input.Status == TaskStatus.Done)
        {
            task.CompleteTask();
        }
        else
        {
            throw new BusinessException("TaskManagement:InvalidStatusChange");
        }

        await _workTaskRepository.UpdateAsync(task);
    }
}