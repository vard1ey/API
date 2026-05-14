using System.ComponentModel.DataAnnotations;

namespace Demoexam_API.Models.DTOs
{
    public class CreateUserDto
    {
        [Required(ErrorMessage = "ФИО обязательно")]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Контакты обязательны")]
        [MaxLength(200)]
        public string Contacts { get; set; } = string.Empty;

        public string Password { get; set; }

        [Required(ErrorMessage = "Роль обязательна")]
        [MaxLength(50)]
        public string Role { get; set; } = string.Empty;
    }
}
