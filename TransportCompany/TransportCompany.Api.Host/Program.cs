using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Scalar.AspNetCore;
using TransportCompany.Api.Host.Exceptions;
using TransportCompany.Api.Host.Middleware;
using TransportCompany.Application;
using TransportCompany.Infrastructure.Nats;
using TransportCompany.Infrastructure.PostgreSql;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(
                namingPolicy: null,
                allowIntegerValues: false));
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("Wasm", policy =>
    {
        policy
            .WithOrigins(
                "https://localhost:7277",
                "http://localhost:5156")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

builder.Services.AddPostgreSqlDatabase(builder.Configuration);
builder.Services.AddApplication();
builder.AddNatsInfrastructure();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<TransportCompanyDbContext>();

    await dbContext.Database.MigrateAsync();
}

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseExceptionHandler();
app.UseCors("Wasm");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapDefaultEndpoints();
app.MapControllers();

app.Run();