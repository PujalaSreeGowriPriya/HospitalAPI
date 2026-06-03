namespace HospitalAPI.Models.Reports
{
    public class DoctorsWithMoreThan2Appointments
    {
        public string DoctorName { get; set; }
        public string Specialization { get; set; }
        public int TotalAppointments { get; set; } = 0;
    }
}
