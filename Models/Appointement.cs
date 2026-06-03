using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalAPI.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; }

        public DateTime? CancelledAt { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

       
        [NotMapped]
        public string PatientName { get; set; }

        [NotMapped]
        public string DoctorName { get; set; }

        [NotMapped]
        public string Specialization { get; set; }

        [NotMapped]
        public decimal ConsultationFee { get; set; }
    }
}