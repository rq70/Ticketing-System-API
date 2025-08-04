using Microsoft.AspNetCore.Identity;
using TicketingSystem.Models;


namespace TicketingSystem.Context
{
    
public static class DataSeeder
{
    public static void SeedInitialUsers(AppDbContext db)
    {
        if (!db.Users.Any())
        {
            var hasher = new PasswordHasher<User>();

            var admin = new User
            {
                Id = Guid.NewGuid(),
                FullName = "Admin User",
                Email = "admin@example.com",
                Role = Role.Admin
            };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

            var employee = new User
            {
                Id = Guid.NewGuid(),
                FullName = "Employee User",
                Email = "employee@example.com",
                Role = Role.Employee
            };
            employee.PasswordHash = hasher.HashPassword(employee, "Employee123!");

            db.Users.AddRange(admin, employee);
            db.SaveChanges();
        }
    }
}
}
