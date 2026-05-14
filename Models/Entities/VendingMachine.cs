using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demoexam_API.Models.Entities
{
    [Table("VendingMachines")]
    public class VendingMachine
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Required]
        [Column("Location")]
        [MaxLength(200)]
        public string Location { get; set; } = string.Empty;

        [Column("Model")]
        [MaxLength(100)]
        public string? Model { get; set; }

        [Column("PaymentType")]
        [MaxLength(50)]
        public string? PaymentType { get; set; }

        [Column("FullIncome")]
        public decimal FullIncome { get; set; }

        [Required]
        [Column("SerialNumber")]
        [MaxLength(50)]
        public string SerialNumber { get; set; } = string.Empty;

        [Required]
        [Column("InventoryNumber")]
        [MaxLength(50)]
        public string InventoryNumber { get; set; } = string.Empty;

        [Required]
        [Column("Manufacturer")]
        [MaxLength(100)]
        public string Manufacturer { get; set; } = string.Empty;

        [Required]
        [Column("ManufactureDate")]
        public DateTime ManufactureDate { get; set; }

        [Column("DateOfCommissioning")]
        public DateTime? DateOfCommissioning { get; set; }

        [Column("LastVerificationDate")]
        public DateTime? LastVerificationDate { get; set; }

        [Column("VerificationInterval")]
        public int? VerificationInterval { get; set; }

        [Column("ResourceHours")]
        public int? ResourceHours { get; set; }

        [Column("DateOfNextFixing")]
        public DateTime? DateOfNextFixing { get; set; }

        [Column("MaintenanceTimeHours")]
        public int? MaintenanceTimeHours { get; set; }

        [Column("MachineStatus")]
        [MaxLength(30)]
        public string? MachineStatus { get; set; }

        [Column("Country")]
        [MaxLength(50)]
        public string? Country { get; set; }

        [Column("InventoryDate")]
        public DateTime? InventoryDate { get; set; }

        [Column("LastCheckByUser")]
        [MaxLength(100)]
        public string? TheLastCheckByUser { get; set; }

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; }
    }
}
