using HospitalAPI.Models;
using HospitalAPI.Repositories;
using HospitalAPI.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace HospitalAPI.Data
{
    public class PatientRepository : IPatientRepository
    {
        private readonly string _connectionString;

        public PatientRepository(DBhelper dbHelper)
        {
            _connectionString = dbHelper.GetConnection();
        }

        // GET ALL
        public List<Patient> GetAllPatients()
        {
            List<Patient> patients = new List<Patient>();
            using(SqlConnection con=new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllPatients", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    patients.Add(new Patient
                    {
                        PatientId = (int)dr["PatientId"],
                        FullName = (string)dr["FullName"],
                        DateOfBirth = (DateTime)dr["DateOfBirth"],
                        Gender = (string)dr["Gender"],
                        PhoneNumber = (string)dr["PhoneNumber"],
                        Email = dr["Email"] == DBNull.Value ? null : (string)dr["Email"],
                        IsActive = (bool)dr["IsActive"],
                        PatientCode = (string)dr["PatientCode"]
                       
                    });
                }
                return patients;
                
            }
        }


        //GetById
        public Patient? GetPatientById(int PatientId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetPatientById", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PatientId", PatientId);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Patient patient = new Patient();

                    patient.PatientId = (int)dr["PatientId"];
                    patient.PatientCode = (string)dr["PatientCode"];
                    patient.FullName = (string)dr["FullName"];
                    patient.DateOfBirth = (DateTime)dr["DateOfBirth"];
                    patient.Gender = (string)dr["Gender"];
                    patient.PhoneNumber = (string)dr["PhoneNumber"];

                    patient.Email = dr["Email"] == DBNull.Value
                                    ? null
                                    : (string)dr["Email"];

                    return patient;
                }

                return null;
            }
        }

        //ADD Patient
        public int AddPatient(Patient patient)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_AddPatient", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FullName", patient.FullName);
                cmd.Parameters.AddWithValue("@DateOfBirth", patient.DateOfBirth);
                cmd.Parameters.AddWithValue("@Gender", patient.Gender);
                cmd.Parameters.AddWithValue("@PhoneNumber", patient.PhoneNumber);

                if (string.IsNullOrEmpty(patient.Email))
                    cmd.Parameters.AddWithValue("@Email", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@Email", patient.Email);
                cmd.Parameters.AddWithValue("@isActive", patient.IsActive);
                cmd.Parameters.AddWithValue("@PatientCode", patient.PatientCode);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        //Update Patient
        public int UpdatePatient(int PatientId, Patient patient)
        {
            using(SqlConnection con=new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdatePatient", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatientId", PatientId);
                cmd.Parameters.AddWithValue("@FullName", patient.FullName);
                cmd.Parameters.AddWithValue("@DateOfBirth", patient.DateOfBirth);
                cmd.Parameters.AddWithValue("@Gender", patient.Gender);
                cmd.Parameters.AddWithValue("@PhoneNumber", patient.PhoneNumber);
                cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(patient.Email) ? DBNull.Value : patient.Email);
                cmd.Parameters.AddWithValue("@IsActive", patient.IsActive);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        //Deactive Patient
        public int DeactivePatient(int PatientId)
        {
            using(SqlConnection con=new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_DeactivePatient", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatientId", PatientId);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
      

    }
}