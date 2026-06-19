using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ResumeVacancyDB.Data;
using ResumeVacancyDB.Models;
using System.Security.Claims;

namespace ResumeVacancyDB.Controllers
{
    /// <summary>
    /// Контроллер для управления резюме соискателя.
    /// Доступен только пользователям с ролью Applicant.
    /// </summary>
    [Authorize(Roles = "Applicant")]
    public class ResumeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ResumeController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Отображает список резюме текущего соискателя.
        /// </summary>
        public IActionResult Index()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var resumes = _context.Resumes
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.UpdatedAt)
                .ToList();

            return View(resumes);
        }

        /// <summary>
        /// Отображает форму создания нового резюме.
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Resume());
        }

        /// <summary>
        /// Обрабатывает создание нового резюме.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Resume resume)
        {
            if (ModelState.IsValid)
            {
                resume.UserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                resume.CreatedAt = DateTime.Now;
                resume.UpdatedAt = DateTime.Now;
                resume.IsActive = true;

                _context.Resumes.Add(resume);
                _context.SaveChanges();

                TempData["Success"] = "Резюме успешно создано!";
                return RedirectToAction(nameof(Index));
            }

            return View(resume);
        }

        /// <summary>
        /// Отображает форму редактирования существующего резюме.
        /// </summary>
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var resume = _context.Resumes
                .FirstOrDefault(r => r.Id == id && r.UserId == userId);

            if (resume == null)
                return NotFound();

            return View(resume);
        }

        /// <summary>
        /// Обрабатывает редактирование резюме.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Resume resume)
        {
            if (id != resume.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                resume.UpdatedAt = DateTime.Now;
                _context.Resumes.Update(resume);
                _context.SaveChanges();

                TempData["Success"] = "Резюме успешно обновлено!";
                return RedirectToAction(nameof(Index));
            }

            return View(resume);
        }

        /// <summary>
        /// Удаляет резюме (мягкое удаление — деактивация).
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var resume = _context.Resumes
                .FirstOrDefault(r => r.Id == id && r.UserId == userId);

            if (resume == null)
                return NotFound();

            resume.IsActive = false;
            resume.UpdatedAt = DateTime.Now;
            _context.SaveChanges();

            TempData["Success"] = "Резюме удалено.";
            return RedirectToAction(nameof(Index));
        }
    }
}