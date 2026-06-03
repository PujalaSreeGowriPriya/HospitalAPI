using HospitalAPI.Models;
using HospitalAPI.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HospitalAPI.Repositories.Implementations
{
    public class AppointmentRepository:IAppointmentRepository
    {
        private readonly string _connectionString;
        public AppointmentRepository(DBhelper dBhelper)
        {
            _connectionString = dBhelper.GetConnection();
        }

        //Book Appointment
        public int BookAppointment(BookAppointment appointment)
        {
            using(SqlConnection con=new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_BookAppointment", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatientId", appointment.PatientId);
                cmd.Parameters.AddWithValue("@DoctorId", appointment.DoctorId);
                cmd.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        //CancelAppointment
        public int CancelAppointment(int AppointmentId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {

                SqlCommand cmd = new SqlCommand("sp_CancelAppointment", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AppointmentId", AppointmentId);
                con.Open();
                return cmd.ExecuteNonQuery();
            }

        }

        //Complete Appointment
        public int CompleteAppointment(int AppointmentId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {

                SqlCommand cmd = new SqlCommand("sp_CompleteAppointment", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AppointmentId", AppointmentId);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        //Get Upcoming appointments
        public List<Appointment> GetUpcomingAppointments()
        {
            List<Appointment> appointments = new List<Appointment>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetUpcomingAppointments", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        appointments.Add(new Appointment
                        {
                            AppointmentId = Convert.ToInt32(dr["AppointmentId"]),
                            PatientId = Convert.ToInt32(dr["PatientId"]),
                            DoctorId = Convert.ToInt32(dr["DoctorId"]),

                            PatientName = dr["PatientName"].ToString(),
                            DoctorName = dr["DoctorName"].ToString(),
                            Specialization = dr["Specialization"].ToString(),

                            AppointmentDate = Convert.ToDateTime(dr["AppointmentDate"]),
                            Status = dr["Status"].ToString(),

                            ConsultationFee = Convert.ToDecimal(dr["ConsultationFee"]),

                            CreatedDate = Convert.ToDateTime(dr["CreatedDate"]),

                            CancelledAt = dr["CancelledAt"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(dr["CancelledAt"])
                        });
                    }
                }
            }

            return appointments;
        }

        //Get Appointment BY Doctor
        public List<Appointment> GetAppointmentsByDoctor(int DoctorId)
        {
            List<Appointment> appointments = new List<Appointment>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetAppointmentsByDoctor", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DoctorId", DoctorId);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        appointments.Add(new Appointment
                        {
                            AppointmentId = Convert.ToInt32(dr["AppointmentId"]),
                            PatientId = Convert.ToInt32(dr["PatientId"]),
                            DoctorId = Convert.ToInt32(dr["DoctorId"]),

                            PatientName = dr["PatientName"].ToString(),
                            DoctorName = dr["DoctorName"].ToString(),
                            Specialization = dr["Specialization"].ToString(),

                            AppointmentDate = Convert.ToDateTime(dr["AppointmentDate"]),
                            Status = dr["Status"].ToString(),

                            ConsultationFee = Convert.ToDecimal(dr["ConsultationFee"]),

                            CreatedDate = Convert.ToDateTime(dr["CreatedDate"]),

                            CancelledAt = dr["CancelledAt"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(dr["CancelledAt"])
                        });
                    }
                }
            }

            return appointments;
        }

        // GetAllAppointements
        public List<Appointment> GetAllAppointements()
        {
            List<Appointment> appointments = new List<Appointment>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetAllAppointments", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        appointments.Add(new Appointment
                        {
                            AppointmentId = Convert.ToInt32(dr["AppointmentId"]),
                            PatientId = Convert.ToInt32(dr["PatientId"]),
                            DoctorId = Convert.ToInt32(dr["DoctorId"]),

                            PatientName = dr["PatientName"].ToString(),
                            DoctorName = dr["DoctorName"].ToString(),
                            Specialization = dr["Specialization"].ToString(),

                            AppointmentDate = Convert.ToDateTime(dr["AppointmentDate"]),
                            Status = dr["Status"].ToString(),

                            ConsultationFee = Convert.ToDecimal(dr["ConsultationFee"]),

                            CreatedDate = Convert.ToDateTime(dr["CreatedDate"]),

                            CancelledAt = dr["CancelledAt"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(dr["CancelledAt"])
                        });
                    }
                }
            }

            return appointments;
        }

    }
}
