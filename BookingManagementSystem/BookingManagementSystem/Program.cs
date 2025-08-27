using BookingManagementSystem.Application;
using BookingManagementSystem.Domain;
using BookingManagementSystem.Infrastructure;
using BookingManagementSystem.Persistence;
using BookingManagementSystem.WebApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationConfigurations(builder.Configuration);
builder.Services.AddInfrastructureConfigurations();
builder.Services.AddSecurityConfigurations(builder.Configuration);

builder.Services.AddDomainConfiguration();
builder.Services.AddPersistenceConfiguration(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseMiddleware<ExceptionHandlerMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();