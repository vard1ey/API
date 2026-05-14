using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demoexam_API.Models.Entities
{
    [Table("Users")]
    public class User
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Required]
        [Column("FullName")]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [Column("Contacts")]
        [MaxLength(200)]
        public string Contacts { get; set; } = string.Empty;

        public string Password { get; set; }

        [Required]
        [Column("Role")]
        [MaxLength(50)]
        public string Role { get; set; } = string.Empty;

        [Column("DateOfCreate")]
        public DateTime DateOfCreate { get; set; }
    }
}
