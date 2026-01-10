using Microsoft.EntityFrameworkCore;
using Todo.Api.Domain.Interfaces;
using Todo.Api.Infrastructure;
using Todo.Api.Infrastructure.Repositories;
using Todo.Api.Middleware;
using Todo.Api.Realtime;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
if (builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseInMemoryDatabase("TestDb"));
}
else
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite("Data Source=todo.db"));
}

// Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

// SignalR
builder.Services.AddSignalR();

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(
                  "http://localhost:5173",
                  "https://localhost:5173",
                  "http://localhost:3000",
                  "https://localhost:3000" 
              )
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Seed database (skip in test environment)
if (!app.Environment.IsEnvironment("Testing"))
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.EnsureCreatedAsync();
        await context.SeedDataAsync();
    }
}

// Configure the HTTP request pipeline
app.UseCors();

app.UseMiddleware<ErrorMiddleware>();

// Static files
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapHub<TasksHub>("/hubs/tasks");

app.Run();

// Make Program class accessible to integration tests
public partial class Program { }
