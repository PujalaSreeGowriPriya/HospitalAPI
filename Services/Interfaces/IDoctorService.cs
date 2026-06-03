using HospitalAPI.Models;

namespace HospitalAPI.Services.Interfaces
{
    public interface IDoctorService
    {
        int AddDoctor(Doctor doctor);
        int UpdateDoctor(int DoctorId, Doctor doctor);
        List<Doctor> GetAllDoctors();
        Doctor GetDoctorById(int DoctorId);
        List<Doctor> GetDoctorsBySpecialization(string specialization);
        List<Doctor> GetAvailableDoctors();
    }
}
