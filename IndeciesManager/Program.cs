using IndeciesManager.Interfaces;
using IndeciesManager.Models;
using IndeciesManager.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var indexPath = Path.Combine(AppContext.BaseDirectory, "lucene-index");
builder.Services.AddSingleton<ILuceneIndexService<Person>>(
    _ => new LuceneIndexService(indexPath));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
