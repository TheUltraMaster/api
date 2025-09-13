using Bucket;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Minio;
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
// Add Export service
builder.Services.AddScoped<IExportService, ExportService>();
// Add Treatment service
builder.Services.AddScoped<ITreatmentService, TreatmentService>();
// Add HttpClient service
builder.Services.AddHttpClient();
// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


// Configurar autenticación con cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "auth_token";
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.Cookie.MaxAge = TimeSpan.FromDays(7);
         options.AccessDeniedPath = "/AccessDenied";
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", policy => policy.RequireRole("Administrador"))
    .AddPolicy("UserOnly", policy => policy.RequireRole("Usuario", "Administrador"));


builder.Services.AddHttpContextAccessor();



string direccion = "138.197.199.155";
int puerto = 9000;
bool ssl = false;

builder.Services.AddMinio(configureClient => configureClient
    .WithEndpoint(direccion, puerto)
    .WithCredentials("minioadmin", "minioadmin")
    .WithSSL(ssl));

// 🔥 Inyectar nuestro servicio MinioService
builder.Services.AddScoped<IMinioService>(sp =>
{
    var minioClient = sp.GetRequiredService<IMinioClient>();
    return new MinioService(minioClient, direccion, puerto, ssl);
});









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








app.MapPost("/api/auth/login", async (HttpContext context, Proyecto.Services.IUserService usuarioService) =>
{
    var username = context.Request.Form["username"].ToString();
    var password = context.Request.Form["password"].ToString();
    
    var user = await usuarioService.AuthenticateAsync(username, password);

    if (user != null)
    {
       
        
         var claims = new List<System.Security.Claims.Claim>
        {
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, user.Username),
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, user.Id.ToString()),
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, user.Isadmin == true ? "Administrador" : "Usuario")
        };


        var identity = new System.Security.Claims.ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new System.Security.Claims.ClaimsPrincipal(identity);
        
        await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        
        context.Response.Redirect("/");
       
    }
    else
    {
        context.Response.Redirect("/login?error=true");
    }
});

app.MapPost("/api/auth/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    context.Response.Redirect("/");
});


app.Run();
