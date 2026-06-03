using HospitalAPI.Models;
using HospitalAPI.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HospitalAPI.Repositories.Implementations
{
    public class DoctorRepository:IDoctorRepository
    {
        private readonly string _connectionString;
        public DoctorRepository(DBhelper dBhelper)
        {
            _connectionString = dBhelper.GetConnection();
        }

        //Adding Doctor
        public int AddDoctor(Doctor doctor)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_AddDoctor", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FullName", doctor.FullName);
                cmd.Parameters.AddWithValue("@Specialization", doctor.Specialization);
                cmd.Parameters.AddWithValue("@PhoneNumber", doctor.PhoneNumber);
                cmd.Parameters.AddWithValue("@ConsultationFee", doctor.ConsultationFee);
                cmd.Parameters.AddWithValue("@IsAvailable", doctor.IsAvailable);
                cmd.Parameters.AddWithValue("@DoctorCode", doctor.DoctorCode);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        //Update Doctor
        public int UpdateDoctor(int DoctorId, Doctor doctor)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateDoctor", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DoctorId", DoctorId);
                cmd.Parameters.AddWithValue("@FullName", doctor.FullName);
                cmd.Parameters.AddWithValue("@Specialization", doctor.Specialization);
                cmd.Parameters.AddWithValue("@PhoneNumber", doctor.PhoneNumber);
                cmd.Parameters.AddWithValue("@ConsultationFee", doctor.ConsultationFee);
                cmd.Parameters.AddWithValue("@IsAvailable", doctor.IsAvailable);
                cmd.Parameters.AddWithValue("@DoctorCode", doctor.DoctorCode);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        //Get All Doctors

        public List<Doctor> GetAllDoctors()
        {
            List<Doctor> doctors = new List<Doctor>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllDoctors", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    doctors.Add(new Doctor
                    {
                        DoctorId = (int)dr["DoctorId"],
                        FullName = (string)dr["FullName"],
                        Specialization = (string)dr["Specialization"],
                        PhoneNumber = (string)dr["PhoneNumber"],
                        ConsultationFee = (decimal)dr["ConsultationFee"],
                        IsAvailable = (bool)dr["IsAvailable"],
                        DoctorCode = (string)dr["DoctorCode"]
                    });
                }
            }
            return doctors;
        }


        //Get Doctor by Id
        public Doctor GetDoctorById(int DoctorId)
        {
            Doctor doctor = null;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetDoctorById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DoctorId", DoctorId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (!dr.HasRows)
                {
                    return null;  // ✅ IMPORTANT FIX
                }

                if (dr.Read())
                {
                    doctor = new Doctor
                    {
                        DoctorId = Convert.ToInt32(dr["DoctorId"]),
                        FullName = dr["FullName"]?.ToString(),
                        Specialization = dr["Specialization"]?.ToString(),
                        PhoneNumber = dr["PhoneNumber"]?.ToString(),
                        ConsultationFee = Convert.ToDecimal(dr["ConsultationFee"]),
                        IsAvailable = Convert.ToBoolean(dr["IsAvailable"]),
                        DoctorCode = dr["DoctorCode"]?.ToString()
                    };
                }
            }

            return doctor;
        }

        public List<Doctor> GetDoctorsBySpecialization(string Specialization)
        {
            List<Doctor> doctors = new List<Doctor>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetDoctorsBySpecialization", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Specialization", Specialization);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    doctors.Add(new Doctor
                    {
                        DoctorId = dr["DoctorId"] != DBNull.Value ? Convert.ToInt32(dr["DoctorId"]) : 0,
                        DoctorCode = dr["DoctorCode"]?.ToString(),
                        FullName = dr["FullName"]?.ToString(),
                        Specialization = dr["Specialization"]?.ToString(),
                        PhoneNumber = dr["PhoneNumber"]?.ToString(),
                        ConsultationFee = dr["ConsultationFee"] != DBNull.Value ? Convert.ToDecimal(dr["ConsultationFee"]) : 0,
                        IsAvailable = dr["IsAvailable"] != DBNull.Value && Convert.ToBoolean(dr["IsAvailable"])
                    });
                }
            }

            return doctors;
        }

        //Get All Available Doctors
        public List<Doctor> GetAvailableDoctors()
        {
            List<Doctor> doctors = new List<Doctor>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllAvailableDoctors", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    doctors.Add(new Doctor
                    {
                        DoctorId = (int)dr["DoctorId"],
                        FullName = (string)dr["FullName"],
                        Specialization = (string)dr["Specialization"],
                        PhoneNumber = (string)dr["PhoneNumber"],
                        ConsultationFee = (decimal)dr["ConsultationFee"],
                        IsAvailable = (bool)dr["IsAvailable"],
                        DoctorCode = (string)dr["DoctorCode"]
                    });
                }
            }
            return doctors;
        }
    }
}