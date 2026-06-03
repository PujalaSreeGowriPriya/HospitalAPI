using HospitalAPI.Models;
using HospitalAPI.Repositories.Interfaces;
using HospitalAPI.Services.Interfaces;

namespace HospitalAPI.Services.Implementations
{
    public class DoctorServices : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;

        public DoctorServices(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        public int AddDoctor(Doctor doctor)
        {
            return _doctorRepository.AddDoctor(doctor);
        }

        public int UpdateDoctor(int doctorId, Doctor doctor)
        {
            return _doctorRepository.UpdateDoctor(doctorId, doctor);
        }

        public List<Doctor> GetAllDoctors()
        {
            return _doctorRepository.GetAllDoctors();
        }

        public Doctor GetDoctorById(int doctorId)
        {
            return _doctorRepository.GetDoctorById(doctorId);
        }

        public List<Doctor> GetDoctorsBySpecialization(string specialization)
        {
            return _doctorRepository.GetDoctorsBySpecialization(specialization);
        }

        public List<Doctor> GetAvailableDoctors()
        {
            return _doctorRepository.GetAvailableDoctors();
        }
    }
}