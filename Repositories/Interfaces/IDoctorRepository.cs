using HospitalAPI.Models;

namespace HospitalAPI.Repositories.Interfaces
{
    public interface IDoctorRepository
    {
        int AddDoctor(Doctor doctor);
        int UpdateDoctor(int doctorId, Doctor doctor);
        List<Doctor> GetAllDoctors();
        Doctor GetDoctorById(int doctorId);
        List<Doctor> GetDoctorsBySpecialization(string specialization);
        List<Doctor> GetAvailableDoctors();

    }
}
