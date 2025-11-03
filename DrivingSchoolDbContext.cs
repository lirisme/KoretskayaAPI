using DrivingSchoolAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DrivingSchoolAPI
{
    public class DrivingSchoolDbContext : DbContext
    {
        public DrivingSchoolDbContext(DbContextOptions<DrivingSchoolDbContext> options) : base(options) {}

        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Student> Students { get; set; }
    }
}