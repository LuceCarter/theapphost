using TheAppHost.Admin;
using TheAppHost.Admin.Components;
using TheAppHost.Admin.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Basic auth
builder.Services.AddAuthentication("BasicAuth")
    .AddScheme<BasicAuthSchemeOptions, BasicAuthHandler>("BasicAuth", null);

builder.Services.AddAuthorizationBuilder()
    .AddDefaultPolicy("AdminOnly", policy => policy.RequireAuthenticatedUser());

builder.Services.AddHttpClient<AdminApiClient>(client =>
{
    client.BaseAddress = new Uri("https+http://api");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();


app.MapDefaultEndpoints();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .RequireAuthorization();

app.Run();
