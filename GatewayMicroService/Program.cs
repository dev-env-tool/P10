using GatewayMicroService;
using GatewayMicroService.Data;
using GatewayMicroService.Middlewares;
using GatewayMicroService.Seed;
using GatewayMicroService.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Ocelot.Cache.Middleware;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using P7CreateRestApi.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

builder.Services.AddIdentityApiEndpoints<IdentityUser>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("GatewayMicroServiceIdentity")));

builder.Services.AddScoped<ILoginService ,LoginService>();


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(
        builder =>
        {
            builder.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MigrateDatabase();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "gateway");
    });
    
}




app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseMiddleware<InterceptMiddleware>();
app.UseMiddleware<ConnectionCheckMiddleware>();  
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});


await IdentitySeedData.EnsurePopulated(app);

app.UseOcelot().Wait();
app.Run();
