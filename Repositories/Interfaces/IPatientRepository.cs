using HospitalAPI.Models;

namespace HospitalAPI.Repositories.Interfaces
{
    public interface IPatientRepository
    {
        int AddPatient(Patient patient);
        int UpdatePatient(int PatientId, Patient patient);
        List<Patient> GetAllPatients();
        Patient? GetPatientById(int patientId);

        int DeactivePatient(int PatientId);
    }
}
