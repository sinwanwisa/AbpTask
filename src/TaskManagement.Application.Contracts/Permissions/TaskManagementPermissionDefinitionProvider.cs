using TaskManagement.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace TaskManagement.Permissions;

public class TaskManagementPermissionDefinitionProvider
    : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var taskGroup = context.AddGroup(
            TaskManagementPermissions.GroupName,
            L("Permission:WorkTasks")
        );
        taskGroup.AddPermission(
           TaskManagementPermissions.WorkTasks.Default,
           L("Permission:WorkTasks")
       );
     

        taskGroup.AddPermission(
            TaskManagementPermissions.WorkTasks.Create,
            L("Permission:WorkTasks.Create")
        );

        taskGroup.AddPermission(
            TaskManagementPermissions.WorkTasks.Edit,
            L("Permission:WorkTasks.Edit")
        );
        taskGroup.AddPermission(
         TaskManagementPermissions.WorkTasks.Delete,
         L("Permission:WorkTasks.Delete")
     );
        taskGroup.AddPermission(
    TaskManagementPermissions.WorkTasks.View,
    L("Permission:WorkTasks.View")
);

        taskGroup.AddPermission(
            TaskManagementPermissions.WorkTasks.ChangeStatus,
            L("Permission:WorkTasks.ChangeStatus")
        );
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<TaskManagementResource>(name);
    }
}
