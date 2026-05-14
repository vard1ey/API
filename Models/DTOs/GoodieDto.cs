namespace Demoexam_API.Models.DTOs
{
    public class GoodieDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int InStock { get; set; }
        public int MinStock { get; set; }
        public decimal? PropensityToSell { get; set; }
    }
}
