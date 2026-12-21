using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement_System.Models
{
    [Table("Tbl_Room")]
    public class Room
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Column(TypeName = "varchar")]
        public string? Name { get; set; }

        [Required]
        [Column("BuildingId")]
        public int BuildingId { get; set; }
        public Building? Building { get; set; }
    }
}
