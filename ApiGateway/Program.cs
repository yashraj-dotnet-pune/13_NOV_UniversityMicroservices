using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Microsoft.AspNetCore.Http;

// Add these using directives for Swagger support
using Microsoft.OpenApi.Models; // <-- This requires the Swashbuckle.AspNetCore NuGet package
using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot();

// Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API Gateway", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Enable Swagger middleware
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Ensure root is handled before Ocelot middleware (avoid Ocelot returning 404)
app.Use(async (context, next) =>
{
    if (context.Request.Path == "/" || context.Request.Path == string.Empty)
    {
        context.Response.ContentType = "text/plain";
        await context.Response.WriteAsync("API Gateway running. Use /courses or /enrollments");
        return;
    }
    await next();
});

// Start Ocelot middleware to proxy routes defined in ocelot.json
await app.UseOcelot();
app.Run();
