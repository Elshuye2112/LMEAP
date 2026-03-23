using LMSEAPSYSTEM.DataSeeder;
using LMSEAPSYSTEM.Interfaces;
using LMSEAPSYSTEM.Models.ApplicationContext;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService,CurrentUserService>();

// Add services to the container.
builder.Services.AddDbContext<LMSEAPDbContext>((provider, options) =>
{
    var currentUser = provider.GetRequiredService<ICurrentUserService>();
    options.UseSqlServer(builder.Configuration.GetConnectionString("LMSEAPSystemConnectionString"));
});
builder.Services.AddControllersWithViews();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<LMSEAPDbContext>();
    DbInitializer.Initialize(context);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
