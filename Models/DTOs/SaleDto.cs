namespace Demoexam_API.Models.DTOs
{
    public class SaleDto
    {
        public int Id { get; set; }
        public int MachineId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal SaleSum { get; set; }
        public DateTime SaleDateTime { get; set; }
        public string? PaymentType { get; set; }
    }
}
