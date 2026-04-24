//using Business.Mapper;
//using Business.Repository;
//using Business.Repository.IRepository;
//using DataAccess.Data;
//using HotelXAI.Web.Components;
//using HotelXAI.Web.Service;
//using HotelXAI.Web.Service.IService;
//using HotelXAI.Web.Services;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;

//var builder = WebApplication.CreateBuilder(args);

//// Add Blazor server components
//builder.Services.AddRazorComponents()
//    .AddInteractiveServerComponents();

//// Add database connection
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<ApplicationDbContext>();

//// Add Identity services
//builder.Services.AddIdentityCore<ApplicationUser>(options =>
//{
//    options.Password.RequireDigit = false;
//    options.Password.RequireLowercase = false;
//    options.Password.RequireUppercase = false;
//    options.Password.RequireNonAlphanumeric = false;
//    options.Password.RequiredLength = 6;
//    options.SignIn.RequireConfirmedAccount = false;
//})
//.AddRoles<IdentityRole>()
//.AddEntityFrameworkStores<ApplicationDbContext>()
//.AddSignInManager<SignInManager<ApplicationUser>>()
//.AddDefaultTokenProviders();

//// Add authentication and authorization
//builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
//    .AddIdentityCookies();

//builder.Services.AddAuthorization();
//builder.Services.AddCascadingAuthenticationState();
//builder.Services.AddHttpContextAccessor();

//// AutoMapper
//builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

//// Repositories
//builder.Services.AddScoped<IHotelRoomRepository, HotelRoomRepository>();
//builder.Services.AddScoped<IHotelImagesRepository, HotelImagesRepository>();
//builder.Services.AddScoped<IHotelAmenityRepository, HotelAmenityRepository>();
//builder.Services.AddScoped<XAIRecommendationService>();

//// File upload service
//builder.Services.AddScoped<IFileUpload, FileUpload>();

//var app = builder.Build();

//// Seed roles and admin user
//using (var scope = app.Services.CreateScope())
//{
//    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
//    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

//    string[] roles = { "Admin", "User", "Volunteer" };

//    foreach (var role in roles)
//    {
//        if (!await roleManager.RoleExistsAsync(role))
//        {
//            await roleManager.CreateAsync(new IdentityRole(role));
//        }
//    }

//    string adminEmail = "saokotie@gmail.com";
//    string adminPassword = "admin123";

//    var adminUser = await userManager.FindByEmailAsync(adminEmail);

//    if (adminUser == null)
//    {
//        adminUser = new ApplicationUser
//        {
//            UserName = adminEmail,
//            Email = adminEmail,
//            EmailConfirmed = true
//        };

//        var result = await userManager.CreateAsync(adminUser, adminPassword);

//        if (result.Succeeded)
//        {
//            await userManager.AddToRoleAsync(adminUser, "Admin");
//        }
//    }
//    else
//    {
//        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
//        {
//            await userManager.AddToRoleAsync(adminUser, "Admin");
//        }
//    }
//}

//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Error", createScopeForErrors: true);
//    app.UseHsts();
//}

//app.UseHttpsRedirection();

//app.UseAuthentication();
//app.UseAuthorization();
//app.UseAntiforgery();

//app.MapStaticAssets();
//app.MapRazorComponents<App>()
//    .AddInteractiveServerRenderMode();

//app.Run();




using Business.Mapper;
using Business.Repository;
using Business.Repository.IRepository;
using DataAccess.Data;
using HotelXAI.Web.Components;
using HotelXAI.Web.Service;
using HotelXAI.Web.Service.IService;
using HotelXAI.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

#region Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
#endregion

#region Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")),
    contextLifetime: ServiceLifetime.Scoped,
    optionsLifetime: ServiceLifetime.Singleton);

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
#endregion

#region Identity (CLEAN SETUP - FIXED)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();
#endregion

#region Authentication & Authorization
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpContextAccessor();
builder.Services.AddRazorPages();
#endregion

#region AutoMapper
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));
#endregion

#region Repositories
builder.Services.AddScoped<IHotelRoomRepository, HotelRoomRepository>();
builder.Services.AddScoped<IHotelImagesRepository, HotelImagesRepository>();
builder.Services.AddScoped<IHotelAmenityRepository, HotelAmenityRepository>();
builder.Services.AddScoped<IHotelServiceRepository, HotelServiceRepository>();
builder.Services.AddScoped<ITestimonialRepository, TestimonialRepository>();
builder.Services.AddScoped<INewsletterSubscriptionRepository, NewsletterSubscriptionRepository>();
builder.Services.AddScoped<ISiteSettingsRepository, SiteSettingsRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<Business.Repository.IRepository.IProfileRepository, Business.Repository.ProfileRepository>();
builder.Services.AddScoped<HotelXAI.Web.Service.IService.IProfileService, HotelXAI.Web.Service.ProfileService>();
builder.Services.AddScoped<XAIRecommendationService>();

#endregion

#region Application Services
// Blazor State Management & Services
builder.Services.AddScoped<BlazorStateService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<IHotelApplicationService, HotelApplicationService>();

#endregion

#region Services
builder.Services.AddScoped<IFileUpload, FileUpload>();
builder.Services.AddSingleton<IEmailSender, HotelXAI.Web.Service.NoOpEmailSender>();
builder.Services.AddHttpClient();
#endregion

var app = builder.Build();

#region Seed Roles + Admin
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    string[] roles = { "Admin", "User", "Volunteer" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    string adminEmail = "saokotie@gmail.com";
    string adminPassword = "admin123";

    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
    else
    {
        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}
#endregion

#region Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
#endregion

#region Endpoints
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
#endregion

app.Run();