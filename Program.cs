using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using InventorySystemMVC.Models;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Add Database (SQL Server)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔹 Add Identity (Login/Register)
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

// 🔹 Add MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 🔹 Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 🔐 Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// 🔹 Default Route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 🔹 Identity Routes
app.MapRazorPages();

app.Run();