using TheAppHost.Api;
using TheAppHost.Api.Controllers;
using TheAppHost.Data;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddMongoDBClient("apphost-db");
builder.AddRedisClient("cache");

builder.Services.AddDataServices();
builder.Services.AddApiServices();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.MapDefaultEndpoints();

app.MapNewsletterEndpoints();
app.MapReleasesEndpoints();
app.MapSubmissionsEndpoints();
app.MapSearchEndpoints();

app.Run();
