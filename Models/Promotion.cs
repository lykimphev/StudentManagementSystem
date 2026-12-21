using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement_System.Models
{
    [Table("Tbl_Promotion")]
    public class Promotion
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Column(TypeName ="varchar")]
        public string? PromotionNo { get; set; }

        [Required]
        [Column("DegreeId")]
        public int DegreeId { get; set; }
        public Degree? Degree { get; set; }

        [Required]
        [Column(TypeName ="date")]
        public DateOnly StartDate { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateOnly EndDate { get; set; }

        

    }
}
