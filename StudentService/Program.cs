using Microsoft.EntityFrameworkCore;
using StudentService.Models;
using System.Net.Http;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<StudentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var courseServiceBase = builder.Configuration["CourseServiceBaseUrl"];

// Register HttpClient - in Development allow untrusted certs (dev-only)
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddHttpClient("CourseService", client =>
    {
        client.BaseAddress = new Uri(courseServiceBase);
    })
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        // Development-only: accept self-signed/untrusted certs
        ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    });
}
else
{
    builder.Services.AddHttpClient("CourseService", client =>
    {
        client.BaseAddress = new Uri(courseServiceBase);
    });
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();