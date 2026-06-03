using HospitalAPI.Models;

namespace HospitalAPI.Repositories.Interfaces
{
    public interface IAppointmentRepository
    {
        int BookAppointment(BookAppointment appointment);
        int CancelAppointment(int AppointmentId);
        int CompleteAppointment(int AppointementId);
        List<Appointment> GetUpcomingAppointments();
        List<Appointment> GetAppointmentsByDoctor(int DoctorId);
        List<Appointment> GetAllAppointements();

    }
}
