using HospitalAPI.Models.Reports;
using Microsoft.PowerBI.Api.Models;

namespace HospitalAPI.Services.Interfaces
{
    public interface IReportsServices
    {
        List<AppointmentReport> GetAppointmentReports();
        List<DoctorsWithMoreThan2Appointments> GetDoctorsWithMoreThan2Appointments();
        List<RevenueBySpecialization> GetRevenueBySpecialization();
        List<AppointmentReport> GetDuplicateAppointmentsReports();
        List<AppointmentReport> Get7DaysAppointmentsReport();
    }
}
