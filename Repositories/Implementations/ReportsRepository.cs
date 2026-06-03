using HospitalAPI.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.PowerBI.Api.Models;
using System.Data;
using HospitalAPI.Models.Reports;

namespace HospitalAPI.Repositories.Implementations
{
    public class ReportsRepository : IReportsRepository
    {
        private readonly string _connectionString;
        public ReportsRepository(DBhelper dBhelper)
        {
            _connectionString = dBhelper.GetConnection();
        }

        public List<AppointmentReport> GetAppointmentReports()
        {
            List<AppointmentReport> reports = new List<AppointmentReport>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetAppointmentReports", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reports.Add(new AppointmentReport
                        {
                            PatientName = (string)reader["PatientName"],
                            DoctorName = (string)reader["DoctorName"],
                            Specialization = (string)reader["Specialization"],
                            AppointmentDate = (string)reader["AppointmentDate"],
                            Status = (string)reader["Status"],
                            Fee = (decimal)(reader["Fee"])
                        });
                    }
                }
            }

            return reports;
        }

        public List<DoctorsWithMoreThan2Appointments> GetDoctorsWithMoreThan2Appointments()
        {
            List<DoctorsWithMoreThan2Appointments> reports = new List<DoctorsWithMoreThan2Appointments>();

            using (SqlConnection con = new SqlConnection(_connectionString)) {
                SqlCommand cmd = new SqlCommand("sp_GetDoctorsWithMoreThan2Appointments", con);
            
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reports.Add(new DoctorsWithMoreThan2Appointments
                        {
                            DoctorName = (string)reader["FullName"],    
                            Specialization = (string)reader["Specialization"], 
                            TotalAppointments = (int)(reader["TotalAppointments"])
                        });
                    }
                }
            }

            return reports;
        }

        public List<RevenueBySpecialization> GetRevenueBySpecialization()
        {
            List<RevenueBySpecialization> reports = new List<RevenueBySpecialization>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetRevenueBySpecialization", con);

                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reports.Add(new RevenueBySpecialization
                        {
                            Specialization = (string)reader["Specialization"],
                            Fee = (decimal)(reader["TotalRevenue"])
                        });
                    }
                }
            }
            return reports;
        }

        public List<AppointmentReport> GetDuplicateAppointmentsReports()
        {
            List<AppointmentReport> reports = new List<AppointmentReport>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetDuplicateAppointments", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reports.Add(new AppointmentReport
                        {
                            PatientName = (string)reader["PatientName"],
                            DoctorName = (string)reader["DoctorName"],
                            Specialization = (string)reader["Specialization"],
                            AppointmentDate = (string)reader["AppointmentDate"],
                            Status = (string)reader["Status"],
                            Fee = (decimal)(reader["Fee"])
                        });
                    }
                }
            }
            return reports;
        }

        public List<AppointmentReport> Get7DaysAppointmentsReport()
        {
            List<AppointmentReport> reports = new List<AppointmentReport>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_Get7DaysAppointments", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reports.Add(new AppointmentReport
                        {
                            PatientName = (string)reader["PatientName"],
                            DoctorName = (string)reader["DoctorName"],
                            Specialization = (string)reader["Specialization"],
                            AppointmentDate = (string)reader["AppointmentDate"],
                            Status = (string)reader["Status"],
                            Fee = (decimal)(reader["Fee"])
                        });
                    }
                }
            }
            return reports;
        }
    }
}
