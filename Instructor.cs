namespace DrivingSchoolAPI.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

        public class Instructor
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(50)]
            public string FirstName { get; set; } = null!;

            [Required]
            [MaxLength(50)]
            public string LastName { get; set; } = null!;

            [Required]
            [EmailAddress]
            public string Email { get; set; } = null!;

            [Required]
            [Phone]
            public string Phone { get; set; } = null!;

            [NotMapped]
            public string FullName => FirstName + " " + LastName;

            public virtual ICollection<Student> Students { get; set; } = new List<Student>();
        }
}
