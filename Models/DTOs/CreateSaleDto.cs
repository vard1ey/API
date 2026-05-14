using System.ComponentModel.DataAnnotations;

namespace Demoexam_API.Models.DTOs
{
    public class CreateSaleDto
    {
        [Required(ErrorMessage = "ID аппарата обязателен")]
        public int MachineId { get; set; }

        [Required(ErrorMessage = "ID товара обязателен")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Количество обязательно")]
        [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть больше 0")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Сумма обязательна")]
        [Range(0.01, 999999.99, ErrorMessage = "Сумма должна быть больше 0")]
        public decimal SaleSum { get; set; }

        public DateTime SaleDateTime { get; set; } = DateTime.Now;

        [MaxLength(20)]
        public string? PaymentType { get; set; }
    }
}
