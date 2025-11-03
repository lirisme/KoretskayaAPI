using DrivingSchoolAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace DrivingSchoolAPI.Models
{
    public class Car
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string LicensePlate { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string Model { get; set; } = null!;

        [Required]
        [MaxLength(10)]
        public string Category { get; set; } = null!;

        public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
    }
}