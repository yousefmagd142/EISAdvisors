using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EISAdvisors.Web.Data;
using EISAdvisors.Web.Services;

var builder = WebApplication.CreateBuilder(args);
var conn = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Server=.;Database=EISAdvisorsDb;Trusted_Connection=True;TrustServerCertificate=True;";
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(conn));
builder.Services.AddDefaultIdentity<IdentityUser>(o => { o.Password.RequiredLength = 8; o.Password.RequireNonAlphanumeric = false; o.Password.RequireUppercase = true; })
    .AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews(); builder.Services.AddRazorPages();
builder.Services.AddScoped<IDbInitializer, DbInitializer>();
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var init = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
    await init.InitializeAsync();
}
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection(); app.UseStaticFiles(); app.UseRouting(); app.UseAuthentication(); app.UseAuthorization();
app.MapControllerRoute(name:"areas", pattern:"{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");
app.MapControllerRoute(name:"default", pattern:"{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
app.Run();
