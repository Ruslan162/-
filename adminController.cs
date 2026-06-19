using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ResumeVacancyDB.Data;
using ResumeVacancyDB.Models;

namespace ResumeVacancyDB.Controllers
{
    /// <summary>
    /// Контроллер панели администратора.
    /// Доступен только пользователям с ролью Admin.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Главная панель администратора со статистикой.
        /// </summary>
        public IActionResult Dashboard()
        {
            ViewBag.TotalUsers = _context.Users.Count();
            ViewBag.ActiveVacancies = _context.Vacancies.Count(v => v.IsActive);
            ViewBag.ActiveResumes = _context.Resumes.Count(r => r.IsActive);
            ViewBag.NewApplications = _context.Applications
                .Count(a => a.AppliedAt.Month == DateTime.Now.Month);
            ViewBag.PendingModeration = _context.Companies
                .Count(c => !c.IsConfirmed);

            return View();
        }

        /// <summary>
        /// Управление пользователями.
        /// </summary>
        public IActionResult Users()
        {
            var users = _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .ToList();

            return View(users);
        }

        /// <summary>
        /// Блокировка/разблокировка пользователя.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleUserStatus(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound();

            user.IsActive = !user.IsActive;
            _context.SaveChanges();

            TempData["Success"] = user.IsActive 
                ? "Пользователь разблокирован." 
                : "Пользователь заблокирован.";

            return RedirectToAction(nameof(Users));
        }

        /// <summary>
        /// Журнал событий с фильтрацией.
        /// </summary>
        public IActionResult AuditLog(string actionFilter, 
            DateTime? dateFrom, DateTime? dateTo)
        {
            var logs = _context.AuditLogs.AsQueryable();

            if (!string.IsNullOrEmpty(actionFilter))
                logs = logs.Where(l => l.Action == actionFilter);

            if (dateFrom.HasValue)
                logs = logs.Where(l => l.CreatedAt >= dateFrom);

            if (dateTo.HasValue)
                logs = logs.Where(l => l.CreatedAt <= dateTo);

            var result = logs
                .OrderByDescending(l => l.CreatedAt)
                .Take(100)
                .ToList();

            ViewBag.ActionFilter = actionFilter;
            ViewBag.DateFrom = dateFrom?.ToString("yyyy-MM-dd");
            ViewBag.DateTo = dateTo?.ToString("yyyy-MM-dd");

            return View(result);
        }

        /// <summary>
        /// Очистка старых записей журнала.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearOldLogs(int days = 30)
        {
            var cutoffDate = DateTime.Now.AddDays(-days);
            var oldLogs = _context.AuditLogs
                .Where(l => l.CreatedAt < cutoffDate);

            _context.AuditLogs.RemoveRange(oldLogs);
            _context.SaveChanges();

            TempData["Success"] = $"Записи старше {days} дней удалены.";
            return RedirectToAction(nameof(AuditLog));
        }

        /// <summary>
        /// Модерация контента.
        /// </summary>
        public IActionResult Moderation()
        {
            ViewBag.PendingVacancies = _context.Vacancies
                .Include(v => v.Company)
                .Where(v => !v.IsActive)
                .ToList();

            ViewBag.PendingCompanies = _context.Companies
                .Where(c => !c.IsConfirmed)
                .ToList();

            return View();
        }
    }
}