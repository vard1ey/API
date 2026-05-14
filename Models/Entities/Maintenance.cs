using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demoexam_API.Models.Entities
{
    [Table("Maintenance")]
    public class Maintenance
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Required]
        [Column("MachineId")]
        public int MachineId { get; set; }

        [Required]
        [Column("MaintenanceDate")]
        public DateTime MaintenanceDate { get; set; }

        [Required]
        [Column("Description")]
        public string Description { get; set; } = string.Empty;

        [Column("Problems")]
        public string? Problems { get; set; }

        [Column("DoneByUser")]
        public int? DoneByUser { get; set; }

        // Навигационные свойства
        [ForeignKey("MachineId")]
        public VendingMachine? VendingMachine { get; set; }

        [ForeignKey("DoneByUser")]
        public User? User { get; set; }
    }
}
