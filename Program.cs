using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using NLog;
using NLog.Web;
using Practice1.Models;

var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Debug("init main");

try
{

    var builder = WebApplication.CreateBuilder(args);
    builder.Logging.ClearProviders();//nlog
    builder.Host.UseNLog();//nlog
    builder.Services.AddControllersWithViews();
    builder.Services.AddDbContextPool<AppDbContext>
        (options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

    builder.Services.Configure<IdentityOptions>(options =>
    {
        options.Password.RequiredLength = 10;
        options.Password.RequiredUniqueChars = 3;
        options.Password.RequireNonAlphanumeric = false;
    });

    builder.Services.AddScoped<IEmployeeRepository, SQLRepository>();
    builder.Services.AddMvc(config => {
        var policy = new AuthorizationPolicyBuilder()
                        .RequireAuthenticatedUser()
                        .Build();
        config.Filters.Add(new AuthorizeFilter(policy));
    });

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("DeleteRolePolicy",
            policy => policy.RequireClaim("Delete Role")
            .RequireClaim("Create Role"));
    });

    builder.Services.ConfigureApplicationCookie(options =>
    {
        options.AccessDeniedPath = new PathString("/Administration/AccessDenied");
    });

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("EditRolePolicy",
            policy => policy.RequireClaim("Edit Role", "true"));
    });

    var app = builder.Build();
    if (!app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
       // app.UseExceptionHandler("/Error"); // Catches 500 errors
    }
    else
    {
        app.UseExceptionHandler("/Error");
        app.UseStatusCodePagesWithReExecute("/Error/{0}");
    }
    //app.UseStatusCodePagesWithRedirects("/Error/{0}");
    //app.UseStatusCodePagesWithReExecute("/Error/{0}");
    app.UseRouting();
    app.UseStaticFiles();
    app.UseAuthentication();
    app.UseAuthorization();


    //app.UseExceptionHandler("/Error");
    app.MapControllerRoute(
        name: "default",
        pattern: "Pragim/{controller=Home}/{action=Index}/{id?}"
        );

    app.MapDefaultControllerRoute();

    app.Run();
}
catch (Exception exception)
{
    logger.Error(exception, "Stopped program because of exception");
    throw;
}
finally
{
    // Ensure to flush and stop internal timers/threads before application-exit
    LogManager.Shutdown();
}
