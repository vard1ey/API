using System.ComponentModel.DataAnnotations;

namespace Demoexam_API.Models.DTOs
{
    public class CreateVendingMachineDto
    {
        [Required(ErrorMessage = "Местоположение обязательно")]
        [MaxLength(250, ErrorMessage = "Максимальная длина 250 символов")]
        public string Location { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Model { get; set; }

        public decimal FullIncome { get; set; }

        [MaxLength(50)]
        public string? PaymentType { get; set; }

        [Required(ErrorMessage = "Серийный номер обязателен")]
        [MaxLength(50)]
        public string SerialNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Инвентарный номер обязателен")]
        [MaxLength(50)]
        public string InventoryNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Производитель обязателен")]
        [MaxLength(100)]
        public string Manufacturer { get; set; } = string.Empty;

        [Required(ErrorMessage = "Дата изготовления обязательна")]
        public DateTime ManufactureDate { get; set; }

        public DateTime? DateOfCommissioning { get; set; }
        public DateTime? LastVerificationDate { get; set; }
        public int? VerificationInterval { get; set; }
        public int? ResourceHours { get; set; }
        public DateTime? DateOfNextFixing { get; set; }
        public int? MaintenanceTimeHours { get; set; }

        [MaxLength(30)]
        public string? MachineStatus { get; set; }

        [MaxLength(50)]
        [RegularExpression(
        "(Россия|Китай|Германия|США|Южная Корея|Италия|Турция|Япония|Польша|Тайвань)",
        ErrorMessage = "Недопустимая страна производства. Допустимые значения: Россия, Китай, Германия, США, Южная Корея, Италия, Турция, Япония, Польша, Тайвань")]
        public string? Country { get; set; }
        public DateTime? InventoryDate { get; set; }

        [MaxLength(100)]
        public string? TheLastCheckByUser { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
