using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Data.Enums;

namespace ViNgocHiep_2123110365.Data.Context
{
    public static class DataSeeder
    {
        public static async Task SeedDataAsync(ApplicationDbContext context)
        {
            if (!await context.Roles.AnyAsync())
            {
                var roles = new[]
                {
                    new Role { Name = "Admin", CreatedAt = DateTime.UtcNow },
                    new Role { Name = "Staff", CreatedAt = DateTime.UtcNow },
                    new Role { Name = "User", CreatedAt = DateTime.UtcNow }
                };

                await context.Roles.AddRangeAsync(roles);
                await context.SaveChangesAsync();
            }

            if (!await context.Users.AnyAsync())
            {
                var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
                var staffRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "Staff");
                var userRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "User");

                string defaultPasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");

                var users = new List<User>
                {
                    new User
                    {
                        Id = Guid.NewGuid(),
                        RoleId = adminRole!.Id,
                        Name = "Admin System",
                        Email = "admin@gmail.com",
                        Password = defaultPasswordHash,
                        Status = UserStatus.Active,
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Id = Guid.NewGuid(),
                        RoleId = staffRole!.Id,
                        Name = "Staff Member",
                        Email = "staff@gmail.com",
                        Password = defaultPasswordHash,
                        Status = UserStatus.Active,
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Id = Guid.NewGuid(),
                        RoleId = userRole!.Id,
                        Name = "Normal User",
                        Email = "user@gmail.com",
                        Password = defaultPasswordHash,
                        Status = UserStatus.Active,
                        CreatedAt = DateTime.UtcNow
                    }
                };

                await context.Users.AddRangeAsync(users);
                await context.SaveChangesAsync();
            }
        }
    }
}