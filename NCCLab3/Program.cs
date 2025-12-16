using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NCCLab3.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register repositories for Dependency Injection
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeRepository6, EmployeeRepository6>();
builder.Services.AddScoped<IEmployeeRepository7, EmployeeRepository7>();
builder.Services.AddSingleton<IDepartmentRepository, DepartmentRepository>();

// Configure Authorization Policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("DepartmentPolicy", policy =>
        policy.RequireClaim("DepartmentClaim", "CanManageDepartment"));

    options.AddPolicy("ViewPolicy", policy =>
        policy.RequireClaim("ViewClaim", "CanViewData"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

// Add Authentication and Authorization middleware
app.UseAuthentication();  // MUST come before UseAuthorization
app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Employee}/{action=Index}/{id?}");

app.Run();
