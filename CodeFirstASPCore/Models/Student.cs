using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using System.ComponentModel.DataAnnotations.Schema;
namespace CodeFirstASPCore.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Column("StudentName",TypeName="varchar(100")]
        [Required]
        public String Name { get; set; }
        [Column("Gender",TypeName="varchar(20)")]
        [Required]
        public String Gender { get; set; }
        [Required]
        public int? Age{ get; set; }
        [Required]
        public int? Standard { get; set; }

    }
}
