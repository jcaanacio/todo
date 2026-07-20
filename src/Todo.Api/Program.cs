using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Todo.Api.Data;
using Todo.Api.Repositories;
using Todo.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

builder.Services.AddOpenApi();

var connectionString =
    builder.Configuration.GetConnectionString("TodoDb")
    ?? throw new InvalidOperationException(
        "Connection string 'TodoDb' was not found.");

builder.Services.AddDbContext<TodoDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddScoped<ITodoService, TodoService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();