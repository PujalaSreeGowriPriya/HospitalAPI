using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalAPI.Models.Reports
{
    [NotMapped]
    public class AppointmentReport
    {
        [Required]
        [StringLength(100)]
        public string PatientName { get; set; }

        [Required]
        [StringLength(100)]
        public string DoctorName { get; set; }

        [Required]
        [StringLength(100)]
        public string Specialization { get; set; }

        [StringLength(50)]
        public string AppointmentDate { get; set; }

        [StringLength(20)]
        public string Status { get; set; }

        [Range(0, 10000)]
        public decimal Fee { get; set; }

        // ✅ ADD THIS
        public int TotalAppointments { get; set; }
    }
}