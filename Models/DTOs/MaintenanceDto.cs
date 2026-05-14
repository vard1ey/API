namespace Demoexam_API.Models.DTOs
{
    public class MaintenanceDto
    {
        public int Id { get; set; }
        public int MachineId { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? Problems { get; set; }
        public int? DoneByUser { get; set; }
    }
}
