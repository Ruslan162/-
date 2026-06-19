using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ResumeVacancyDB.Data;
using ResumeVacancyDB.Models;
using System.Security.Claims;

namespace ResumeVacancyDB.Controllers
{
    /// <summary>
    /// Контроллер для работы с вакансиями.
    /// Поддерживает поиск, просмотр и управление вакансиями.
    /// </summary>
    public class VacancyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VacancyController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Поиск вакансий с фильтрацией.
        /// Доступно всем пользователям и гостям.
        /// </summary>
        [HttpGet]
        public IActionResult Search(string keyword, string industry, 
            decimal? salaryFrom, string employmentType, string city)
        {
            var vacancies = _context.Vacancies
                .Include(v => v.Company)
                .Where(v => v.IsActive)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                vacancies = vacancies.Where(v => 
                    v.Title.Contains(keyword) || 
                    v.Description.Contains(keyword));
            }

            if (!string.IsNullOrEmpty(industry))
            {
                vacancies = vacancies.Where(v => 
                    v.Company.Industry == industry);
            }

            if (!string.IsNullOrEmpty(employmentType))
            {
                vacancies = vacancies.Where(v => 
                    v.EmploymentType == employmentType);
            }

            if (salaryFrom.HasValue)
            {
                vacancies = vacancies.Where(v => 
                    v.SalaryTo >= salaryFrom);
            }

            var result = vacancies
                .OrderByDescending(v => v.PublishedAt)
                .ToList();

            ViewBag.Keyword = keyword;
            ViewBag.Industry = industry;
            ViewBag.SalaryFrom = salaryFrom;
            ViewBag.EmploymentType = employmentType;

            return View(result);
        }

        /// <summary>
        /// Детальный просмотр вакансии.
        /// </summary>
        [HttpGet]
        public IActionResult Details(int id)
        {
            var vacancy = _context.Vacancies
                .Include(v => v.Company)
                .FirstOrDefault(v => v.Id == id && v.IsActive);

            if (vacancy == null)
                return NotFound();

            return View(vacancy);
        }

        /// <summary>
        /// Отклик на вакансию.
        /// Доступно только соискателям.
        /// </summary>
        [Authorize(Roles = "Applicant")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Apply(int vacancyId, int resumeId)
        {
            var existing = _context.Applications
                .FirstOrDefault(a => a.VacancyId == vacancyId && 
                                     a.ResumeId == resumeId);

            if (existing != null)
            {
                TempData["Error"] = "Вы уже откликались на эту вакансию.";
                return RedirectToAction(nameof(Details), new { id = vacancyId });
            }

            var application = new Application
            {
                VacancyId = vacancyId,
                ResumeId = resumeId,
                Status = "Pending",
                AppliedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.Applications.Add(application);
            _context.SaveChanges();

            TempData["Success"] = "Вы успешно откликнулись на вакансию!";
            return RedirectToAction(nameof(Details), new { id = vacancyId });
        }

        /// <summary>
        /// Мои вакансии (для работодателя).
        /// </summary>
        [Authorize(Roles = "Employer")]
        public IActionResult MyVacancies()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var company = _context.Companies.FirstOrDefault(c => c.UserId == userId);

            if (company == null)
                return RedirectToAction("Create", "Company");

            var vacancies = _context.Vacancies
                .Where(v => v.CompanyId == company.Id)
                .OrderByDescending(v => v.PublishedAt)
                .ToList();

            return View(vacancies);
        }
    }
}