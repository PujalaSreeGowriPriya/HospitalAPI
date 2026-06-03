using HospitalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        //  GET ALL DOCTORS
        [HttpGet]
        public IActionResult GetAllDoctor()
        {
            var doctors = _doctorService.GetAllDoctors();

            if (doctors != null && doctors.Any())
                return StatusCode(200, doctors);

            return StatusCode(404, "No doctors found");
        }

        //  GET BY ID
        [HttpGet("{DoctorId}")]
        public IActionResult GetDoctorById(int DoctorId)
        {
            var doctor = _doctorService.GetDoctorById(DoctorId);

            if (doctor != null)
                return StatusCode(200, doctor);

            return StatusCode(404, "Doctor not found");
        }

        //  ADD DOCTOR
        [HttpPost]
        public IActionResult AddDoctor([FromBody] Models.Doctor doctor)
        {
            if (!ModelState.IsValid)
                return StatusCode(400, "Invalid doctor data");

            int result = _doctorService.AddDoctor(doctor);

            if (result > 0)
                return StatusCode(201, "Doctor added successfully");

            return StatusCode(400, "Failed to add doctor");
        }

        // UPDATE DOCTOR
        [HttpPut("{DoctorId}")]
        public IActionResult UpdateDoctor(int DoctorId, [FromBody] Models.Doctor doctor)
        {
            if (!ModelState.IsValid)
                return StatusCode(400, "Invalid doctor data");

            int result = _doctorService.UpdateDoctor(DoctorId, doctor);

            if (result > 0)
                return StatusCode(200, "Doctor updated successfully");

            return StatusCode(404, "Doctor not found");
        }

        //  GET BY SPECIALIZATION
        [HttpGet("specialization/{specialization}")]
        public IActionResult GetDoctorsBySpecialization(string specialization)
        {
            var doctors = _doctorService.GetDoctorsBySpecialization(specialization);

            if (doctors != null && doctors.Any())
                return StatusCode(200, doctors);

            return StatusCode(404, "No doctors found with the given specialization");
        }

        //  GET AVAILABLE
        [HttpGet("available")]
        public IActionResult GetAvailableDoctors()
        {
            var doctors = _doctorService.GetAvailableDoctors();

            if (doctors != null && doctors.Any())
                return StatusCode(200, doctors);

            return StatusCode(404, "No available doctors found");
        }
    }
}