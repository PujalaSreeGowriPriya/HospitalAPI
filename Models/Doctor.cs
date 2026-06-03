using System.ComponentModel.DataAnnotations;

namespace HospitalAPI.Models
{
    public class Doctor
    {
            [Key]
            public int DoctorId { get; set; }

            [Required]
            [StringLength(50)]
        public string FullName { get; set; }

            [Required]
            [StringLength(50)]
            public string Specialization { get; set; }

            [Required]
            [StringLength(15)]
            public string PhoneNumber { get; set; }

            [Required]
            public decimal ConsultationFee { get; set; }

            public bool IsAvailable { get; set; } = true;
        [Required]
        [StringLength(10)]
        public string DoctorCode { get; set; }

        
    }
    }

