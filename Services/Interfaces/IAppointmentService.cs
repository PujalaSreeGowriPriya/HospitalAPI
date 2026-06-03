using HospitalAPI.Models;

namespace HospitalAPI.Services.Interfaces
{
    public interface IAppointmentService
    {
        int BookAppointment(BookAppointment appointment);
        int CancelAppointment(int AppointmentId);
        int CompleteAppointment(int AppointementId);
        List<Appointment> GetUpcomingAppointments();
        List<Appointment> GetAppointmentsByDoctor(int DoctorId);
        List<Appointment> GetAllAppointements();
    }
}
