using ModbusMonitorWeb.Repositories;
using ModbusMonitorWeb.Services;
using ModbusMonitorWeb.Services.AuthService;
using ModbusMonitorWeb.Services.LoggerService;
using ModbusMonitorWeb.Services.ModbusService;

var builder = WebApplication.CreateBuilder(args);
string mySqlConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddControllersWithViews();
// Session
builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromMinutes(30);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
});
// Repos
builder.Services.AddSingleton<IModbusRepository>(new MySqlModbusRepository(mySqlConnectionString));
builder.Services.AddSingleton<IAuthRepository>(new MySqlAuthRepository(mySqlConnectionString));
builder.Services.AddSingleton<IDeviceRepository>(new MySqlDeviceRepository(mySqlConnectionString));
builder.Services.AddSingleton<IAlarmRepository>(new MySqlAlarmRepository(mySqlConnectionString));
//Services
builder.Services.AddSingleton<InMemoryCacheService>();
builder.Services.AddSingleton<AuthService>();
builder.Services.AddHostedService<ModbusPollingService>();
builder.Services.AddHostedService<LoggerService>();


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

// Bật Session
app.UseSession();

// Middleware kiểm tra đăng nhập
app.Use(async (context, next) =>
{
    var path = context.Request.Path;

    // Bỏ qua check cho các trang Login, CSS, JS, ảnh
    if (!path.StartsWithSegments("/Auth") &&
        !path.StartsWithSegments("/css") &&
        !path.StartsWithSegments("/js") &&
        string.IsNullOrEmpty(context.Session.GetString("Username")))
    {
        context.Response.Redirect("/Auth/Login");
        return;
    }

    await next();
});

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();
