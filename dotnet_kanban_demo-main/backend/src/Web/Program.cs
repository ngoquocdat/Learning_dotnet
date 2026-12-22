using System.Reflection;
using Kanban.Application;
using Kanban.Infrastructure;
using Kanban.Infrastructure.Data;
using Kanban.Web;
using Kanban.Web.Middleware;
using Mapster;
using Kanban.Application.Users.DTOs;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMapster();
// TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
TypeAdapterConfig.GlobalSettings.Scan(typeof(UserMapping).Assembly);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(
    builder.Configuration.GetConnectionString("Kanban") ?? "Data Source=kanban-v2.db");
builder.AddWebServices();

var app = builder.Build();
app.UseExceptionHandler();
app.UseCors("frontend");
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Kanban API v1"));
}

await app.Services.InitialiseDatabaseAsync();
app.MapEndpoints();
app.Run();