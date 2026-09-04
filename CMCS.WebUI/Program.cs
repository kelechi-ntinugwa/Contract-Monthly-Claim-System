using CMCS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using CMCS.Domain.Entities;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddRazorPages();

// Register Repositories
builder.Services.AddScoped<CMCS.Application.Interfaces.IClaimRepository, CMCS.Infrastructure.Repositories.ClaimRepository>();
builder.Services.AddScoped<CMCS.Application.Interfaces.IDocumentRepository, CMCS.Infrastructure.Repositories.DocumentRepository>();

// Register Services
builder.Services.AddScoped<CMCS.Application.Interfaces.IClaimService, CMCS.Application.Services.ClaimService>();
builder.Services.AddScoped<CMCS.Application.Interfaces.IDocumentService, CMCS.Application.Services.DocumentService>();
builder.Services.AddScoped<CMCS.Application.Interfaces.IAIService, CMCS.Application.Services.AIService>();
builder.Services.AddScoped<CMCS.Application.Interfaces.IAuditService, CMCS.Infrastructure.Services.AuditService>();
builder.Services.AddScoped<CMCS.Application.Interfaces.IReportService, CMCS.Application.Services.ReportService>();
builder.Services.AddScoped<CMCS.Application.Interfaces.ISettingService, CMCS.Infrastructure.Services.SettingService>();

builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
    
    try {
        await CMCS.Infrastructure.Data.DbSeeder.SeedRolesAndUsersAsync(scope.ServiceProvider);
    } catch (Exception ex) {
        Console.WriteLine($"Error seeding data: {ex.Message}");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseMiddleware<CMCS.WebUI.Middlewares.ExceptionHandlingMiddleware>();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

app.Run();
