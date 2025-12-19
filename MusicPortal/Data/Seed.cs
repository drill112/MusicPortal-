using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MusicPortal.DAL.Entities;
using MusicPortal.Models;

namespace MusicPortal.Data
{
    public static class Seed
    {
        public static async Task RunAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var db = services.GetRequiredService<ApplicationDbContext>();

            foreach (var role in new[] { "Admin", "User" })
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));

            var adminEmail = "admin@music.local";
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    IsApproved = true
                };
                var res = await userManager.CreateAsync(admin, "Admin123$");
                if (res.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            if (!await db.Genres.AnyAsync())
            {
                db.Genres.AddRange(
                    new Genre { Name = "Rock" },
                    new Genre { Name = "Pop" },
                    new Genre { Name = "Hip-Hop" },
                    new Genre { Name = "Jazz" }
                );
                await db.SaveChangesAsync();
            }
        }
    }
}

