using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResumeVacancyDB.Models
{
    /// <summary>
    /// Модель отклика соискателя на вакансию.
    /// Отслеживает статус рассмотрения кандидата.
    /// </summary>
    public class Application
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Vacancy")]
        public int VacancyId { get; set; }

        [Required]
        [ForeignKey("Resume")]
        public int ResumeId { get; set; }

        [Required]
        [MaxLength(30)]
        [Display(Name = "Статус")]
        public string Status { get; set; } = "Pending";
        // Pending - Рассматривается
        // Interview - Приглашен на собеседование
        // Accepted - Принят
        // Rejected - Отклонен

        [Display(Name = "Заметка работодателя")]
        public string Note { get; set; }

        [Display(Name = "Дата отклика")]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}")]
        public DateTime AppliedAt { get; set; } = DateTime.Now;

        [Display(Name = "Дата обновления")]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Навигационные свойства
        public Vacancy Vacancy { get; set; }
        public Resume Resume { get; set; }
    }
}