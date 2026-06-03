using HospitalAPI.Models;
using HospitalAPI.Repositories.Interfaces;
using HospitalAPI.Services.Interfaces;

namespace HospitalAPI.Services.Implementations
{
    public class AppointmentServices:IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentrepo;
        public AppointmentServices(IAppointmentRepository appointmentrepo)
        {
            _appointmentrepo = appointmentrepo;
        }

        public int BookAppointment(BookAppointment appointment)
        {
            return _appointmentrepo.BookAppointment(appointment);
        }

       
        public int CompleteAppointment(int AppointmentId)
        {
            return _appointmentrepo.CompleteAppointment(AppointmentId);
        }

        public List<Appointment> GetUpcomingAppointments()
        {
            return _appointmentrepo.GetUpcomingAppointments();
        }
        public List<Appointment> GetAppointmentsByDoctor(int DoctorId)
        {
            return _appointmentrepo.GetAppointmentsByDoctor(DoctorId);
        }

       
        public int CancelAppointment(int AppointmentId)
        {
            return _appointmentrepo.CancelAppointment(AppointmentId);
        }

        public List<Appointment> GetAllAppointements()
        {
            return _appointmentrepo.GetAllAppointements();
        }
    }
}
