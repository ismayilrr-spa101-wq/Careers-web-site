using Careers_wab_site.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<CareersDbContext>(options=>
{
    options.UseSqlServer("Server=.;Database=Career;Trusted_Connection=True;TrustServerCertificate=True;");
});
var app = builder.Build();
app.UseStaticFiles();
app.MapControllerRoute(
   name:"default",
   pattern:"{controller=Home}/{action=Index}"
    );


app.Run();
