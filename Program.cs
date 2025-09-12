using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using Proyecto.Components;
using Proyecto.Data;

var builder = WebApplication.CreateBuilder(args);

dotenv.net.DotEnv.Load();
// Add MudBlazor services
builder.Services.AddMudServices();
builder.Services.AddDbContext<ProyectoContext>(opt => opt.UseMySQL(Environment.GetEnvironmentVariable("conexion")));
// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
