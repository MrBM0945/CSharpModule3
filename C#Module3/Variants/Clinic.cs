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
    [Table("doctors")]
    public class Doctor
    {
        [Key, Column("id")] public int Id { get; set; }
        [Column("name")] public string Name { get; set; } = string.Empty;
        [Column("specialty")] public string Specialty { get; set; } = string.Empty;
    }

    [Table("patients")]
    public class Patient
    {
        [Key, Column("id")] public int Id { get; set; }
        [Column("name")] public string Name { get; set; } = string.Empty;
        [Column("birth_year")] public short BirthYear { get; set; }
    }

    [Table("appointments")]
    public class Appointment
    {
        [Key, Column("id")] public int Id { get; set; }
        [Column("doctor_id")] public int DoctorId { get; set; }
        [Column("patient_id")] public int PatientId { get; set; }
        [Column("appointment_date")] public DateTime AppointmentDate { get; set; }
        [Column("cost")] public decimal? Cost { get; set; }
    }

    public class ClinicContext : DbContext
    {
        private readonly string _connStr;
        public ClinicContext(string connStr) => _connStr = connStr;

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseNpgsql(_connStr);
    }


}
