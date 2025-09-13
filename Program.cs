using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using Proyecto;
using Proyecto.Components;
using Proyecto.Data;
using Proyecto.Services;


var builder = WebApplication.CreateBuilder(args);

dotenv.net.DotEnv.Load();
// Add MudBlazor services
builder.Services.AddMudServices();
builder.Services.AddDbContext<ProyectoContext>(opt => opt.UseMySQL(Environment.GetEnvironmentVariable("conexion")));
// Add BCrypt service
builder.Services.AddScoped<Bycript.IBCryptService, Bycript.BCryptService>();
// Add User service
builder.Services.AddScoped<IUserService, UserService>();
// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ProyectoContext>();
    var bcryptService = scope.ServiceProvider.GetRequiredService<Bycript.IBCryptService>() as Bycript.BCryptService;

    context.Database.EnsureCreated();
    DataSeeder.SeedUsers(context, bcryptService!);
    DataSeeder.SeedEnfermedades(context);
    DataSeeder.SeedEtapas(context);
    DataSeeder.SeedTratamientos(context);
}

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
