using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

/*
 * Some personal preferences on urls settings
 */

builder.Services.Configure<RouteOptions>((o) =>
{
    o.LowercaseUrls = true;
    o.LowercaseQueryStrings = false;
    o.AppendTrailingSlash = true;
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

/*
 // de-comment this once you start to create comments on endpoint handlers
 builder.Services.AddSwaggerGen(opts =>
            {
                var file = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                opts.IncludeXmlComments(
                Path.Combine(AppContext.BaseDirectory, file));
            });
 */


//db connection

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDbContext<SomniaDevContext>(o =>
        o.UseSqlServer(builder.Configuration.GetConnectionString("CiclilavariziaDev")));
}

// CORS
var AnyOrigin = "_anyOrigin";
var LiveServerOrigin = "_liveServerOrigin";
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy(name: AnyOrigin, policy =>
        {
            policy.AllowAnyOrigin()
            //policy.WithOrigins("http://localhost:4200") // this is the SPA made with angular
            .AllowAnyHeader()
            .AllowAnyMethod();
        });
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

if (builder.Environment.IsDevelopment())
{
    app.UseCors(AnyOrigin);
}

app.MapControllers();

app.Run();
