using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demoexam_API.Models.Entities
{
    [Table("Sales")]
    public class Sale
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Required]
        [Column("MachineId")]
        public int MachineId { get; set; }

        [Required]
        [Column("ProductId")]
        public int ProductId { get; set; }

        [Required]
        [Column("Quantity")]
        public int Quantity { get; set; }

        [Required]
        [Column("SaleSum")]
        public decimal SaleSum { get; set; }

        [Column("SaleDateTime")]
        public DateTime SaleDateTime { get; set; }

        [Column("PaymentType")]
        [MaxLength(20)]
        public string? PaymentType { get; set; }

        // Навигационные свойства (для связей)
        [ForeignKey("MachineId")]
        public VendingMachine? VendingMachine { get; set; }

        [ForeignKey("ProductId")]
        public Goodie? Goodie { get; set; }
    }
}
