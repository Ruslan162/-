using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeVacancyDB.Models
{
    /// <summary>
    /// Модель вакансии, размещаемой работодателем.
    /// </summary>
    public class Vacancy
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Company")]
        [Display(Name = "Компания")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Укажите название должности")]
        [MaxLength(100)]
        [Display(Name = "Название должности")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Опишите обязанности")]
        [Display(Name = "Описание")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Укажите требования")]
        [Display(Name = "Требования")]
        public string Requirements { get; set; }

        [Display(Name = "Зарплата от")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal? SalaryFrom { get; set; }

        [Display(Name = "Зарплата до")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal? SalaryTo { get; set; }

        [Required]
        [MaxLength(30)]
        [Display(Name = "Тип занятости")]
        public string EmploymentType { get; set; } // FullTime, PartTime, Remote, Project

        [Display(Name = "Активна")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Опубликована")]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}")]
        public DateTime PublishedAt { get; set; } = DateTime.Now;

        // Навигационные свойства
        public Company Company { get; set; }
        public ICollection<Application> Applications { get; set; }
        public ICollection<Favorite> Favorites { get; set; }
    }
}