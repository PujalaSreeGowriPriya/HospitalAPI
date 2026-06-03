namespace HospitalAPI.Models
{
    public class BookAppointment
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
    }

}
