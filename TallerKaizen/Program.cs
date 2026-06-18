using Serilog;
using TallerKaizen.Servicios;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));


builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();

builder.Services.AddAuthentication("MyCookieAuth")
    .AddCookie("MyCookieAuth", options =>
    {
        options.LoginPath = "/Home/Index";
        options.ExpireTimeSpan = TimeSpan.FromHours(1);
        options.AccessDeniedPath = "/Account/AccessDenied";
    });


builder.Services.AddTransient<IRepositorioArea, RepositorioArea>();
builder.Services.AddTransient<IRepositorioOrdenUsuario, RepositorioOrdenUsuario>();
builder.Services.AddTransient<IRepositorioUsuario, RepositorioUsuario>();
builder.Services.AddTransient<IRepositorioOrdenUsuarioAdmin, RepositorioOrdenUsuarioAdmin>();
builder.Services.AddTransient<IRepositorioDepartamento, RepositorioDepartamento>();
builder.Services.AddTransient<IRepositorioImagen, RepositorioImagen>();
builder.Services.AddTransient<IRepositorioOrdenResponsable, RepositorioOrdenResponsable>();
builder.Services.AddTransient<IRepositorioOrdenAsignar, RepositorioOrdenAsignar>();
builder.Services.AddTransient<IRepositorioOrdenEstatus, RepositorioOrdenEstatus>();
builder.Services.AddTransient<IRepositorioConfiguracion, RepositorioConfiguracion>();
builder.Services.AddTransient<IRepositorioRol, RepositorioRol>();
builder.Services.AddTransient<IRepositorioPlan, RepositorioPlan>();
builder.Services.AddTransient<ICorreoService, OCorreoService>();
builder.Services.AddTransient<IRepositorioTipoRequerimiento, RepositorioTipoRequerimiento>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

try
{
    Log.Information("Iniciando la aplicación...");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "La aplicación falló al iniciar.");
}
finally
{
    Log.CloseAndFlush();
}
