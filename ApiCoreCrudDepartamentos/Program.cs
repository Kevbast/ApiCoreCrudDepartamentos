using ApiCoreCrudDepartamentos.Data;
using ApiCoreCrudDepartamentos.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

//resolvemos dependencias
string connectionString = builder.Configuration.GetConnectionString("SqlAzure");
builder.Services.AddTransient<RepositoryDepartamento>();
builder.Services.AddDbContext<DepartamentoContext>(options => options.UseSqlServer(connectionString));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
}
    app.MapOpenApi();

//llamamos a SCALAR
app.MapScalarApiReference();
// Redirigir la ruta raíz (/) a la página de Scalar
app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
