using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using ResumeVacancyDB.Data;
using ResumeVacancyDB.Models;

namespace ResumeVacancyDB.Controllers
{
    /// <summary>
    /// Контроллер для аутентификации и управления учетными записями.
    /// </summary>
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Отображает форму входа в систему.
        /// </summary>
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// Обрабатывает вход пользователя в систему.
        /// Проверяет учетные данные и создает сессию с cookie-аутентификацией.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(u => 
                u.Email == email && u.PasswordHash == password);

            if (user == null || !user.IsActive)
            {
                ViewBag.Error = "Неверный email или пароль";
                return View();
            }

            // Создание claims для cookie-аутентификации
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, 
                CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, 
                principal);

            // Логирование входа
            LogAction(user.Id, user.FullName, user.Role, 
                "Вход в систему", GetIpAddress());

            // Перенаправление в зависимости от роли
            return user.Role switch
            {
                "Applicant" => RedirectToAction("Index", "Resume"),
                "Employer" => RedirectToAction("MyVacancies", "Vacancy"),
                "Admin" => RedirectToAction("Dashboard", "Admin"),
                _ => RedirectToAction("Index", "Home")
            };
        }

        /// <summary>
        /// Выход из системы. Очищает сессию пользователя.
        /// </summary>
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = User.FindFirst(ClaimTypes.Name)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            if (userId != null)
            {
                LogAction(int.Parse(userId), userName, userRole, 
                    "Выход из системы", GetIpAddress());
            }

            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);
            
            return RedirectToAction("Login");
        }

        /// <summary>
        /// Доступ запрещен.
        /// </summary>
        public IActionResult AccessDenied()
        {
            return View();
        }

        /// <summary>
        /// Вспомогательный метод для логирования действий.
        /// </summary>
        private void LogAction(int userId, string userName, string userRole, 
            string action, string ipAddress)
        {
            _context.AuditLogs.Add(new AuditLog
            {
                UserId = userId,
                UserName = userName,
                UserRole = userRole,
                Action = action,
                Details = $"{action}: {userName}",
                IpAddress = ipAddress,
                CreatedAt = DateTime.Now
            });
            _context.SaveChanges();
        }

        /// <summary>
        /// Получение IP-адреса пользователя.
        /// </summary>
        private string GetIpAddress()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        }
    }
}