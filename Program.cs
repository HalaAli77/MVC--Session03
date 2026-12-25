using GymManagementMVC.Data;
using GymManagementMVC.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register MVC.
builder.Services.AddControllersWithViews();

// Register the database context and repository.
builder.Services.AddDbContext<GymDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("GymDb")));

builder.Services.AddScoped<IPlanRepository, PlanRepository>();

var app = builder.Build();

// Create the database and add a few sample plans the first time the app runs.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GymDbContext>();
    db.Database.EnsureCreated();

    if (!db.Plans.Any())
    {
        db.Plans.AddRange(
            new GymManagementMVC.Models.Plan
            {
                Name = "Basic Plan",
                Description = "Access to gym equipment",
                DurationDays = 30,
                Price = 300,
                IsActive = true
            },
            new GymManagementMVC.Models.Plan
            {
                Name = "Monthly Plan",
                Description = "Full gym access for one month",
                DurationDays = 30,
                Price = 500,
                IsActive = true
            }
        );

        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Plan}/{action=Index}/{id?}");

app.Run();
