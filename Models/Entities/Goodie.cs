using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demoexam_API.Models.Entities
{
        [Table("Goodies")]
        public class Goodie
        {
            [Key]
            [Column("Id")]
            public int Id { get; set; }

            [Required]
            [Column("Name")]
            [MaxLength(200)]
            public string Name { get; set; } = string.Empty;

            [Required]
            [Column("Description")]
            [MaxLength(150)]
            public string Description { get; set; } = string.Empty;

            [Required]
            [Column("Price")]
            public decimal Price { get; set; }

            [Required]
            [Column("InStock")]
            public int InStock { get; set; }

            [Required]
            [Column("MinStock")]
            public int MinStock { get; set; }

            [Column("PropensityToSell")]
            public decimal? PropensityToSell { get; set; }
        }
    }
