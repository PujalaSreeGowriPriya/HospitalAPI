using Microsoft.PowerBI.Api.Models;
using HospitalAPI.Models.Reports;
namespace HospitalAPI.Repositories.Interfaces
{
    public interface IReportsRepository
    {
        List<AppointmentReport> GetAppointmentReports();
        List<DoctorsWithMoreThan2Appointments> GetDoctorsWithMoreThan2Appointments();
        List<RevenueBySpecialization> GetRevenueBySpecialization();
        List<AppointmentReport> GetDuplicateAppointmentsReports();
        List<AppointmentReport> Get7DaysAppointmentsReport();
    }
}
