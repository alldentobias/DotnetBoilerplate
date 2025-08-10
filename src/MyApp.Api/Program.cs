using System.Data;
using FluentValidation;
using MediatR;
using Microsoft.Data.SqlClient;
using MyApp.Application.Common.Behaviors;
using MyApp.Application.Users.Queries;

var builder = WebApplication.CreateBuilder(args);

// Configuration
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MediatR + FluentValidation (scans Application assembly)
builder.Services.AddMediatR(typeof(GetUsersQuery).Assembly);
builder.Services.AddValidatorsFromAssembly(typeof(GetUsersQuery).Assembly);
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// Dapper: register IDbConnection
builder.Services.AddScoped<IDbConnection>(sp =>
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
