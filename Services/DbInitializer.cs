using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using EISAdvisors.Web.Data;
using EISAdvisors.Web.Models;

namespace EISAdvisors.Web.Services
{
    public interface IDbInitializer { Task InitializeAsync(); }

    public class DbInitializer : IDbInitializer
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _config;

        public DbInitializer(ApplicationDbContext db, UserManager<IdentityUser> um, RoleManager<IdentityRole> rm, IConfiguration cfg)
        { _db = db; _userManager = um; _roleManager = rm; _config = cfg; }

        public async Task InitializeAsync()
        {
            await _db.Database.MigrateAsync();
            var roleName = _config["AdminUser:Role"] ?? "Admin";
            if (!await _roleManager.RoleExistsAsync(roleName))
                await _roleManager.CreateAsync(new IdentityRole(roleName));

            var email = _config["AdminUser:Email"] ?? "admin@eisadvisors.com";
            var pass  = _config["AdminUser:Password"] ?? "Admin@12345!";
            var admin = await _userManager.FindByEmailAsync(email);
            if (admin is null)
            {
                admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var res = await _userManager.CreateAsync(admin, pass);
                if (res.Succeeded) await _userManager.AddToRoleAsync(admin, roleName);
            }

            if (!await _db.Videos.AnyAsync())
            {
                _db.Videos.AddRange(
                    new Video { Title="Intro to EIS Advisors", TitleAr="مقدمة عن EIS Advisors", YouTubeUrl="https://www.youtube.com/watch?v=ysz5S6PUM-U", DisplayOrder=1, IsPublished=true },
                    new Video { Title="Our Training Approach", TitleAr="منهجيتنا في التدريب", YouTubeUrl="https://www.youtube.com/watch?v=dQw4w9WgXcQ", DisplayOrder=2, IsPublished=true },
                    new Video { Title="Consulting Services", TitleAr="الخدمات الاستشارية", YouTubeUrl="https://www.youtube.com/watch?v=jNQXAC9IVRw", DisplayOrder=3, IsPublished=true },
                    new Video { Title="Operations Management", TitleAr="إدارة العمليات", YouTubeUrl="https://www.youtube.com/watch?v=oHg5SJYRHA0", DisplayOrder=4, IsPublished=true }
                );
                await _db.SaveChangesAsync();
            }

            if (!await _db.PageContents.AnyAsync())
            {
                _db.PageContents.AddRange(PageContentTemplates.GetSeedData());
                await _db.SaveChangesAsync();
            }
        }
    }
}
