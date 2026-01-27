using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EISAdvisors.Web.Models;

namespace EISAdvisors.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Video> Videos => Set<Video>();
        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    }
}
