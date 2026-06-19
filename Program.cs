using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ResumeVacancyDB.Data;

var builder = WebApplication.CreateBuilder(args);

// Подключение к базе данных MS SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Настройка аутентификации через cookies
builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

// Добавление MVC
builder.Services.AddControllersWithViews();

// Настройка политик авторизации по ролям
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ApplicantOnly", 
        policy => policy.RequireRole("Applicant"));
    options.AddPolicy("EmployerOnly", 
        policy => policy.RequireRole("Employer"));
    options.AddPolicy("AdminOnly", 
        policy => policy.RequireRole("Admin"));
});

var app = builder.Build();

// Конвейер middleware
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

// Маршрутизация
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Применение миграций при запуске
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

app.Run();