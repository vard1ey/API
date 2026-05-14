using System.ComponentModel.DataAnnotations;

namespace Demoexam_API.Models.DTOs
{
    public class CreateMaintenanceDto
    {
        [Required(ErrorMessage = "ID аппарата обязателен")]
        public int MachineId { get; set; }

        [Required(ErrorMessage = "Дата обслуживания обязательна")]
        public DateTime MaintenanceDate { get; set; }

        [Required(ErrorMessage = "Описание обязательно")]
        public string Description { get; set; } = string.Empty;

        public string? Problems { get; set; }
        public int? DoneByUser { get; set; }
    }
}
