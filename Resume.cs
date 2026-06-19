using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeVacancyDB.Models
{
    /// <summary>
    /// Модель резюме соискателя.
    /// Содержит информацию об образовании, опыте работы и навыках.
    /// </summary>
    public class Resume
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("User")]
        [Display(Name = "Соискатель")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Укажите желаемую должность")]
        [MaxLength(100)]
        [Display(Name = "Желаемая должность")]
        public string DesiredPosition { get; set; }

        [Display(Name = "Желаемая зарплата")]
        [DisplayFormat(DataFormatString = "{0:N0} руб.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal? DesiredSalary { get; set; }

        [Required(ErrorMessage = "Укажите образование")]
        [Display(Name = "Образование")]
        public string Education { get; set; }

        [Required(ErrorMessage = "Укажите опыт работы")]
        [Display(Name = "Опыт работы")]
        public string WorkExperience { get; set; }

        [Required(ErrorMessage = "Укажите навыки")]
        [Display(Name = "Навыки")]
        public string Skills { get; set; }

        [Required(ErrorMessage = "Укажите город")]
        [MaxLength(50)]
        [Display(Name = "Город")]
        public string City { get; set; }

        [Display(Name = "Активно")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Создано")]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Обновлено")]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Навигационные свойства
        public User User { get; set; }
        public ICollection<Application> Applications { get; set; }
    }
}