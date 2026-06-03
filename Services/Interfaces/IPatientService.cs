using HospitalAPI.Models;

namespace HospitalAPI.Services.Interfaces
{
    public interface IPatientService
    {
       
            int AddPatient(Patient patient);
            
            int UpdatePatient(int  patientId, Patient patient);
        List<Patient> GetAllPatients();
        Patient GetPatientById(int PatientId);

        int DeactivePatient(int PatientId);
        }
    }


