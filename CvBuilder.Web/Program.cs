using CvBuilder.Application.Interfaces;
using CvBuilder.Application.Services;
using CvBuilder.Domain.Entities;
using CvBuilder.Domain.Interfaces;
using CvBuilder.Infrastructure.Data;
using CvBuilder.Infrastructure.Repositories;
using CvBuilder.Infrastructure.Seed;
using CvBuilder.Infrastructure.Services;
using CvBuilder.Infrastructure.Identity;
using CvBuilder.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;

// Step 0: Ensure ContentRootPath points to CvBuilder.Web even if launched from the parent solution folder
var currentDir = Directory.GetCurrentDirectory();
var contentRoot = Directory.Exists(Path.Combine(currentDir, "wwwroot"))
    ? currentDir
    : (Directory.Exists(Path.Combine(currentDir, "CvBuilder.Web", "wwwroot"))
        ? Path.Combine(currentDir, "CvBuilder.Web")
        : AppContext.BaseDirectory);

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = contentRoot
});

// Step 1: Configure QuestPDF Community license (free for community/open-source use)
QuestPDF.Settings.License = LicenseType.Community;

// Step 2: Register Entity Framework Core with MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<CvBuilderDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Step 3: Register ASP.NET Core Identity with our ApplicationUser and IdentityRole
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<CvBuilderDbContext>()
.AddDefaultTokenProviders();

// Step 4: Configure Cookie Authentication paths
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
});

// Step 5: Register Repositories (Scoped = one instance per HTTP request)
builder.Services.AddScoped<ICvRepository, CvRepository>();
builder.Services.AddScoped<ITemplateRepository, TemplateRepository>();
builder.Services.AddScoped<IJobApplicationRepository, JobApplicationRepository>();

// Step 6: Register Application and Infrastructure Services (Scoped)
builder.Services.AddScoped<ICvService, CvService>();
builder.Services.AddScoped<ITemplateService, TemplateService>();
builder.Services.AddScoped<IJobApplicationService, JobApplicationService>();
builder.Services.AddScoped<IPdfService, QuestPdfService>();
builder.Services.AddScoped<IAtsService, AtsService>();
builder.Services.AddScoped<ISuggestionService, SuggestionService>();
builder.Services.AddScoped<IUserTierService, UserTierService>();

// Step 7: HttpClient registered for future external integrations; not used by default.
builder.Services.AddHttpClient();

// Step 8: Register MVC Controllers and Views
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IAccountEmailSender, SmtpAccountEmailSender>();

var app = builder.Build();

// Step 9: Create the database schema and seed templates/users on first run
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await DbSeeder.SeedAsync(services);
}

// Step 10: Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();

app.UseRouting();

// Authentication must always come BEFORE Authorization
app.UseAuthentication();
app.UseAuthorization();

// Step 11: Map default MVC route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
