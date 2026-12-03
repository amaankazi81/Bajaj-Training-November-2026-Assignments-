using Microsoft.EntityFrameworkCore;
using PO.Application;
using PO.DAL;
using PO.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<WebAPIDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("WebApiConStr")));


builder.Services.AddRepositoryRegistrations();
builder.Services.AddServiceRegistrations();

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();  //for swagger
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();      //for swagger

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
