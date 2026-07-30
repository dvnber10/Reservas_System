using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ReservasFondoXYZ.Common;
using ReservasFondoXYZ.Common.InternalModels;
using ReservasFondoXYZ.Common.Services;
using ReservasFondoXYZ.Data;
using ReservasFondoXYZ.Data.Entities;
using ReservasFondoXYZ.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
// Configuración de DbContext para inyectar el contexto de base de datos en los controladores
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ReservasContext>(options =>
    options.UseSqlServer(connectionString));

// Configuración de Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 4;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequiredUniqueChars = 0;
    }
)
    .AddEntityFrameworkStores<ReservasContext>()
    .AddDefaultTokenProviders();

// configuracion de cookies para autenticacion
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});


// inyeccion de los repositorios
builder.Services.AddScoped<SedeRepository>();
builder.Services.AddScoped<AlojamientoRepository>();
builder.Services.AddScoped<TemporadaRepository>();
builder.Services.AddScoped<TarifaRepository>();
builder.Services.AddScoped<ReservaRepository>();

// inyecccion de los servicios de negocio
builder.Services.AddScoped<SedeService>();
builder.Services.AddScoped<AlojamientoService>();
builder.Services.AddScoped<TemporadaService>();
builder.Services.AddScoped<TarifaService>();
builder.Services.AddScoped<ReservaService>();

// inyeccion de las configuraciones smtp
builder.Services.Configure<SmtpSettings>( builder.Configuration.GetSection("SmtpSettings"));
builder.Services.AddTransient<IEmailService, EmailService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
