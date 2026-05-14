using System.ComponentModel.DataAnnotations;

namespace Demoexam_API.Models.DTOs
{
    public class CreateGoodieDto
    {
        [Required(ErrorMessage = "Название обязательно")]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Описание обязательно")]
        [MaxLength(150)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Цена обязательна")]
        [Range(0.01, 999999.99, ErrorMessage = "Цена должна быть больше 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Количество обязательно")]
        [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
        public int InStock { get; set; }

        [Required(ErrorMessage = "Минимальный запас обязателен")]
        [Range(1, int.MaxValue, ErrorMessage = "Минимальный запас должен быть больше 0")]
        public int MinStock { get; set; }

        public decimal? PropensityToSell { get; set; }
    }
}
