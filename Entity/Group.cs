using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PR_23_102Budarnyj4.Entity
{
    [Table("Group")]
    public class Group
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdGroup { get; set; }

        [Required]
        [StringLength(10)]
        public string Title { get; set; } = string.Empty;

        [StringLength(3)]
        public string? CourseNumber { get; set; }

        public int IdSpeciality { get; set; }
    }
}