
using HospitalAPI.Data;
using HospitalAPI.Models;
using HospitalAPI.Repositories.Interfaces;
using static HospitalAPI.Services.PatientServices;
using HospitalAPI.Services.Interfaces;

namespace HospitalAPI.Services
{
    public class PatientServices : IPatientService
    {
        private readonly IPatientRepository _repo;
        public PatientServices(IPatientRepository repo)
        {
            _repo = repo;
        }


        int IPatientService.AddPatient(Patient patient)
        {
            return _repo.AddPatient(patient);
        }

        int IPatientService.UpdatePatient(int patientId, Patient patient)
        {
            return _repo.UpdatePatient(patientId, patient);
        }

        List<Patient> IPatientService.GetAllPatients()
        {
            return _repo.GetAllPatients();
        }

        Patient IPatientService.GetPatientById(int PatientId)
        {
            return _repo.GetPatientById(PatientId);
        }

        int IPatientService.DeactivePatient(int PatientId)
        {
            return _repo.DeactivePatient(PatientId);
        }
    }
}

