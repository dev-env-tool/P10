using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using MongoDB.Driver;
using PatientNoteMicroService;
using PatientNoteMicroService.Classes;
using PatientNoteMicroService.Context;
using PatientNoteMicroService.Repositories;
using PatientNoteMicroService.Services;
using SharedLibrary;

var builder = WebApplication.CreateBuilder(args);


//builder.Services.Configure<PatientNoteDatabaseSettings>(
//builder.Configuration.GetSection("PatientNoteDatabase"));
//builder.Services.AddSingleton<MongoDbService>();
builder.Services.AddDbContext<MongoDbContext>(options =>
options.UseMongoDB(builder.Configuration.GetSection("PatientNoteDatabase:ConnectionString").Value,
builder.Configuration.GetSection("PatientNoteDatabase:DatabaseName").Value));
//options.UseMongoDB("mongodb://localhost:27017","PatientNoteDB"));

builder.Services.AddScoped<IPatientNoteMSService, PatientNoteNoteMSService>();
builder.Services.AddScoped<IPatientNoteMSRepository, PatientNoteMSRepository>();


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    await app.SeedDatabase();
}

var optionsBuilder = new DbContextOptionsBuilder<MongoDbContext>();

optionsBuilder.UseMongoDB(builder.Configuration.GetSection("PatientNoteDatabase:ConnectionString").Value, builder.Configuration.GetSection("PatientNoteDatabase:DatabaseName").Value);

using var context = new MongoDbContext(optionsBuilder.Options);


MongoClient mongo = new MongoClient();
PatientNote ping = new PatientNote(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow, "fder");
try
{
    var test = mongo.GetDatabase("PatientNoteDB");
    var com = new BsonDocumentCommand<BsonDocument>(new BsonDocument("ping", 1));

    var resultat = await test.RunCommandAsync<BsonDocument>(com);
    bool test1 = false;
}
catch (MongoException e)
{

}

bool canConnect = context.Database.CanConnect();
Console.WriteLine(canConnect ? "MongoDB Connection OK" : "MongoDB connection failed");

//app.UseHttpsRedirection();

app.UseAuthorization();
app.UseMiddleware<RestrictAccessMiddleware>();
app.MapControllers();

app.Run();
