namespace DrivingSchoolAPI.Models
{
    using System.ComponentModel.DataAnnotations;

        public class Student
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
            public int InstructorId { get; set; }

            [Required]
            public DateTime RegistrationDate { get; set; } = DateTime.Now;

            public virtual Instructor Instructor { get; set; } = null!;
        }
}
