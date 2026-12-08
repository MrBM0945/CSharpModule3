using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace C_Module3.Variants
{
    [Table("students")]
    public class Student
    {
        [Key, Column("id")] public int Id { get; set; }
        [Column("name")] public string Name { get; set; } = string.Empty;
        [Column("group_name")] public string GroupName { get; set; } = string.Empty;
    }

    [Table("courses")]
    public class Course
    {
        [Key, Column("id")] public int Id { get; set; }
        [Column("title")] public string Title { get; set; } = string.Empty;
        [Column("credits")] public short Credits { get; set; }
        [Column("teacher")] public string Teacher { get; set; } = string.Empty;
    }

    [Table("enrollments")]
    public class Enrollment
    {
        [Key, Column("id")] public int Id { get; set; }
        [Column("student_id")] public int StudentId { get; set; }
        [Column("course_id")] public int CourseId { get; set; }
        [Column("grade")] public short? Grade { get; set; }
    }

    public class UniversityContext : DbContext
    {
        private readonly string _connStr;
        public UniversityContext(string connStr) => _connStr = connStr;

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseNpgsql(_connStr);
    }
}
