using Core.Constants;
using Core.Settings;
using DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DAL.Data.Seeding
{
    public class Data_Seeder : IData_Seeder
    {
        private readonly PawPawDbContext _db_Context;
        private readonly UserManager<User> _user_Manager;
        private readonly RoleManager<IdentityRole> _role_Manager;
        private readonly Admin_Settings _admin_Settings;
        private readonly ILogger<Data_Seeder> _logger;

        public Data_Seeder(
            PawPawDbContext db_Context,
            UserManager<User> user_Manager,
            RoleManager<IdentityRole> role_Manager,
            IOptions<Admin_Settings> admin_Options,
            ILogger<Data_Seeder> logger)
        {
            _db_Context = db_Context;
            _user_Manager = user_Manager;
            _role_Manager = role_Manager;
            _admin_Settings = admin_Options.Value;
            _logger = logger;
        }

        public async Task Seed_Async()
        {
            await _db_Context.Database.MigrateAsync();
            await Seed_Roles_Async();
            await Seed_Default_Admin_Async();
        }

        private async Task Seed_Roles_Async()
        {
            foreach (var role in Roles_Constants.All)
            {
                if (!await _role_Manager.RoleExistsAsync(role))
                {
                    var result = await _role_Manager.CreateAsync(new IdentityRole(role));
                    if (result.Succeeded)
                        _logger.LogInformation("Seeded role: {Role}", role);
                    else
                        _logger.LogError("Failed to seed role {Role}: {Errors}",
                            role, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }

        private async Task Seed_Default_Admin_Async()
        {
            if (string.IsNullOrWhiteSpace(_admin_Settings.Email) ||
                string.IsNullOrWhiteSpace(_admin_Settings.Password))
            {
                _logger.LogWarning("Admin settings missing — skipping default admin seeding.");
                return;
            }

            var existing = await _user_Manager.FindByEmailAsync(_admin_Settings.Email);
            if (existing is not null)
            {
                if (!await _user_Manager.IsInRoleAsync(existing, Roles_Constants.Admin))
                    await _user_Manager.AddToRoleAsync(existing, Roles_Constants.Admin);
                return;
            }

            var admin = new User
            {
                UserName = _admin_Settings.User_Name,
                Email = _admin_Settings.Email,
                EmailConfirmed = true,
                PhoneNumber = _admin_Settings.Phone_Number,
                PhoneNumberConfirmed = true,
                Full_Name = _admin_Settings.Full_Name
            };

            var create_Result = await _user_Manager.CreateAsync(admin, _admin_Settings.Password);
            if (!create_Result.Succeeded)
            {
                _logger.LogError("Failed to seed default admin: {Errors}",
                    string.Join(", ", create_Result.Errors.Select(e => e.Description)));
                return;
            }

            await _user_Manager.AddToRoleAsync(admin, Roles_Constants.Admin);
            _logger.LogInformation("Seeded default admin user: {Email}", _admin_Settings.Email);
        }
    }
}
