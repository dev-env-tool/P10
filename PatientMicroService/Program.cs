using Microsoft.EntityFrameworkCore;
using PatientMicroService.Repositories;
using PatientMicroService.Referential;
using PatientMicroService.Services;
using PatientMicroService;
using SharedLibrary;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IPatientMSService, PatientMSService>();
builder.Services.AddScoped<IPatientMSRepository, PatientMSRepository>();

var referentialConnectionString = builder.Configuration.GetConnectionString("PatientMSReferential") ?? 
    throw new InvalidOperationException("Connection string 'PatientMSReferential' not found.");

builder.Services.AddDbContext<PatientMSReferential>(options =>
options.UseSqlServer(referentialConnectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.SeedDatabase();
    app.UseSwaggerUI( options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "api");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseMiddleware<RestrictAccessMiddleware>();

app.MapControllers();

var optionsBuilder = new DbContextOptionsBuilder<PatientMSReferential>();

optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=PatientMSReferential;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");

using var context = new PatientMSReferential(optionsBuilder.Options);
bool canConnect = context.Database.CanConnect();
Console.WriteLine(canConnect ? "SQL Connection OK" : "SQL connection failed");


app.Run();
