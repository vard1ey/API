namespace Demoexam_API.Models.DTOs
{
    public class VendingMachineDto
    {
        public int Id { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? Model { get; set; }
        public string? PaymentType { get; set; }
        public decimal FullIncome { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public string InventoryNumber { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public DateTime ManufactureDate { get; set; }
        public DateTime? DateOfCommissioning { get; set; }
        public DateTime? LastVerificationDate { get; set; }
        public int? VerificationInterval { get; set; }
        public int? ResourceHours { get; set; }
        public DateTime? DateOfNextFixing { get; set; }
        public int? MaintenanceTimeHours { get; set; }
        public string? MachineStatus { get; set; }
        public string? Country { get; set; }
        public DateTime? InventoryDate { get; set; }
        public string? TheLastCheckByUser { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
