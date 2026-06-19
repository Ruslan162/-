using System.ComponentModel.DataAnnotations;

namespace ResumeVacancyDB.Models
{
    /// <summary>
    /// Модель пользователя системы.
    /// Базовая сущность для соискателей, работодателей и администраторов.
    /// </summary>
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Пароль обязателен")]
        [MaxLength(256)]
        [DataType(DataType.Password)]
        public string PasswordHash { get; set; }

        [Required(ErrorMessage = "ФИО обязательно")]
        [MaxLength(150)]
        [Display(Name = "ФИО")]
        public string FullName { get; set; }

        [Required]
        [MaxLength(20)]
        public string Role { get; set; } // Applicant, Employer, Admin

        [MaxLength(20)]
        [Display(Name = "Телефон")]
        public string Phone { get; set; }

        [Display(Name = "Активен")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Дата регистрации")]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Навигационные свойства
        public ICollection<Resume> Resumes { get; set; }
        public Company Company { get; set; }
        public ICollection<Favorite> Favorites { get; set; }
        public ICollection<Notification> Notifications { get; set; }
        public ICollection<AuditLog> AuditLogs { get; set; }
    }
}