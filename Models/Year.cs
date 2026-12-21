using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement_System.Models
{
    [Table("Tbl_Year")]
    public class Year
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Column(TypeName= "varchar")]
        public string? YearNo { get; set; }

        [Required]
        [Column("PromotionId")]
        public int PromotionId { get; set; }
        public Promotion? Promotion { get; set; }


        [Required]
        [Column("GradeId")]
        public int GradeId { get; set; }
        public Grade? Grade { get; set; }

        [Required]
        [Column(TypeName ="date")]
        public DateOnly StartDate { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateOnly EndDate { get; set; }
    }
}
