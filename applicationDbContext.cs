using Microsoft.EntityFrameworkCore;
using ResumeVacancyDB.Models;

namespace ResumeVacancyDB.Data
{
    /// <summary>
    /// Контекст базы данных.
    /// Обеспечивает подключение к MS SQL Server и управление сущностями.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Таблицы базы данных
        public DbSet<User> Users { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Resume> Resumes { get; set; }
        public DbSet<Vacancy> Vacancies { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Уникальность отклика: один соискатель не может откликнуться дважды на одну вакансию
            modelBuilder.Entity<Application>()
                .HasIndex(a => new { a.VacancyId, a.ResumeId })
                .IsUnique();

            // Ограничение: избранное должно содержать либо вакансию, либо резюме
            modelBuilder.Entity<Favorite>()
                .HasCheckConstraint("CK_Favorites_Type",
                    "(VacancyId IS NOT NULL AND ResumeId IS NULL) OR " +
                    "(VacancyId IS NULL AND ResumeId IS NOT NULL)");

            // Индекс для быстрого поиска по email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Начальные данные (seed)
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Email = "admin@system.ru",
                    PasswordHash = "admin123",
                    FullName = "Администратор Системы",
                    Role = "Admin",
                    Phone = "+7 (000) 000-00-00",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                }
            );
        }
    }
}