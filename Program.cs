using EfCore.Components;
using EfCore.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Testing;Trusted_Connection=true;MultipleActiveResultSets=true"));
var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureDeleted();
    context.Database.EnsureCreated();
    
    if (!context.TicketTasks.Any())
    {
        var tasks = new List<TicketTask>
        {
            new TicketTask 
            { 
                Title = "Complete project documentation", 
                DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(3)),
                TagIds = new List<int> { 1, 2, 3 }
            },
            new TicketTask 
            { 
                Title = "Fix critical bug in authentication", 
                DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-2)),
                TagIds = new List<int> { 1, 4 }
            },
            new TicketTask 
            { 
                Title = "Design new dashboard layout", 
                DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7)),
                TagIds = new List<int> { 2, 5 }
            },
            new TicketTask 
            { 
                Title = "Update dependencies to latest versions", 
                DueDate = DateOnly.FromDateTime(DateTime.Today),
                TagIds = new List<int> { 3, 4 }
            },
            new TicketTask 
            { 
                Title = "Implement user profile settings", 
                DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(14)),
                TagIds = new List<int> { 1, 2, 5 }
            },
            new TicketTask 
            { 
                Title = "Write unit tests for API endpoints", 
                DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(5)),
                TagIds = new List<int> { 3, 6 }
            },
            new TicketTask 
            { 
                Title = "Optimize database queries", 
                DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-5)),
                TagIds = new List<int> { 4, 6 }
            },
            new TicketTask 
            { 
                Title = "Create mobile responsive design", 
                DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(10)),
                TagIds = new List<int> { 2, 5, 6 }
            },
            new TicketTask 
            { 
                Title = "Setup CI/CD pipeline", 
                DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
                TagIds = new List<int> { 3, 4, 6 }
            },
            new TicketTask 
            { 
                Title = "Review and merge pull requests", 
                DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-1)),
                TagIds = new List<int> { 1, 3 }
            }
        };
        
        context.TicketTasks.AddRange(tasks);
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    var context = builder.Services.BuildServiceProvider().GetService<AppDbContext>();
    context.Database.EnsureDeleted();
    context.Database.EnsureCreated();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
