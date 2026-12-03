using eCommerce.Application;
using eCommerce.DAL;
using eCommerce.Mvc.UI.CiustomMiddleware;
using eCommerce.Mvc.UI.Data;
using eCommerce.Mvc.UI.Filters;
using eCommerce.Mvc.UI.GlobalException;
using eCommmerce.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<eCommerceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("eCommConStr")));

builder.Services.AddDbContext<SecurityDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("eCommConStr")));

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<SecurityDbContext>();

//builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<SecurityDbContext>();

builder.Services.AddInfrastructureRegistrations();
builder.Services.AddServiceRegistrations();
builder.Services.AddHttpClient();
builder.Services.AddMemoryCache();

builder.Services.AddSession(sessionConfig =>
{
    sessionConfig.Cookie.HttpOnly = true;
    sessionConfig.Cookie.IsEssential = true;
    //sessionConfig.Cookie.Expiration = new TimeSpan(00, 10, 0);
});

builder.Services.AddControllersWithViews(config =>
{
    config.Filters.Add(new BajajGlobalFilter());
});

builder.Services.AddRazorPages();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

//app.UseExceptionHandler();

//if (!app.Environment.IsDevelopment())
//{
//    app.UseHsts();
//}

// Configure the HTTP request pipeline.
app.UseExceptionHandler("/Home/Error");

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseStatusCodePagesWithReExecute("/Home/NotFound");

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

#region Seed Security Data
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var roles = new[] { "Admin", "Customer" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}
//Creating Users  - This block will get executed everytime the application starts/restarts. We are seeding the users
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    string adminUser = "admin2@ecommerce.com";
    string adminPassword = "Welcome@123";
    if (await userManager.FindByEmailAsync(adminUser) == null)
    {
        var user = new ApplicationUser() { UserName = adminUser, Email = adminUser };
        await userManager.CreateAsync(user, adminPassword);
        await userManager.AddToRoleAsync(user, "Admin");
    }
}
#endregion

//Function MiddleWare
app.Use(async (context, next) =>
{
    Console.WriteLine($"Before Function Middleware: {context.Request.Path}");
    await next();
    Console.WriteLine($"After Function Middleware: {context.Request.Path}");
});

//Class Middleware
app.UseMiddleware<LoggingMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();

app.Run();
