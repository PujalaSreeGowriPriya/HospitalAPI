using HospitalAPI.Models.Reports;
using HospitalAPI.Repositories.Interfaces;
using HospitalAPI.Services.Interfaces;

namespace HospitalAPI.Services.Implementations
{
    public class ReportsServices : IReportsServices
    {
        private readonly IReportsRepository _reportsRepository;
        public ReportsServices(IReportsRepository reportsRepository)
        {
            _reportsRepository = reportsRepository;
        }
            public List<AppointmentReport> GetAppointmentReports()
            {
                return _reportsRepository.GetAppointmentReports();
        }
    
            public List<DoctorsWithMoreThan2Appointments> GetDoctorsWithMoreThan2Appointments()
            {
            return _reportsRepository.GetDoctorsWithMoreThan2Appointments();
            }
    
            public List<RevenueBySpecialization> GetRevenueBySpecialization()
            {
                return _reportsRepository.GetRevenueBySpecialization();
            }
    
            public List<AppointmentReport> GetDuplicateAppointmentsReports()
            {
            return _reportsRepository.GetDuplicateAppointmentsReports();
        }
    
            public List<AppointmentReport> Get7DaysAppointmentsReport()
            {
               return _reportsRepository.Get7DaysAppointmentsReport();
        }
    }
}
