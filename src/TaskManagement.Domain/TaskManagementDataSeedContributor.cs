using System;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;

namespace TaskManagement;

public class TaskManagementDataSeedContributor
    : IDataSeedContributor, ITransientDependency
{
    private readonly IIdentityRoleRepository _roleRepository;
    private readonly IdentityUserManager _userManager;

    public TaskManagementDataSeedContributor(
        IIdentityRoleRepository roleRepository,
        IdentityUserManager userManager)
    {
        _roleRepository = roleRepository;
        _userManager = userManager;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        // Roles
        await CreateRoleIfNotExistsAsync("leader");
        await CreateRoleIfNotExistsAsync("member");

        // Users
        await CreateUserAsync(
            "leader@demo.com",
            "leader",
            "leader");

        await CreateUserAsync(
            "member@demo.com",
            "member",
            "member");
    }

    private async Task CreateRoleIfNotExistsAsync(string roleName)
    {
        if (await _roleRepository.FindByNormalizedNameAsync(
            roleName.ToUpper()) != null)
        {
            return;
        }

        await _roleRepository.InsertAsync(
            new IdentityRole(Guid.NewGuid(), roleName)
        );
    }

    private async Task CreateUserAsync(
        string email,
        string password,
        string role)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user != null)
        {
            return;
        }

        user = new IdentityUser(
            Guid.NewGuid(),
            email,
            email
        );

        await _userManager.CreateAsync(user, password);
        await _userManager.AddToRoleAsync(user, role);
    }
}
