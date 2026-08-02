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
        public DbSet<Media> Medias => Set<Media>();
        public DbSet<PageContent> PageContents => Set<PageContent>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<PageContent>()
                .HasIndex(p => new { p.PageKey, p.SectionKey, p.ItemIndex, p.FieldKey })
                .IsUnique();

            builder.Entity<PageContent>()
                .HasOne(p => p.Media)
                .WithMany()
                .HasForeignKey(p => p.MediaId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
