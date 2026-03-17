using Application.Infrastructure.DependencyInjection;
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// FastEndpoints
builder.Services.AddFastEndpoints();
builder.Services.SwaggerDocument();

// AutoMapper
//builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Infraestructura
builder.Services.AddInfrastructure(builder.Configuration);

// Core - registrar handlers manualmente
builder.Services.AddScoped<
    Application.Core.Interfaces.Handlers.ICreateUserHandler,
    Application.Core.UseCases.Users.CreateUserHandler>();

var app = builder.Build();

//app.MapGet("/", () => "Hello World!");

app.UseFastEndpoints();

app.UseSwaggerGen();

app.Run();
