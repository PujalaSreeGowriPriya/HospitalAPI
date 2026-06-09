using HospitalAPI.Models;
using HospitalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAPI.Controllers
{

    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
   

    public class PatientController : ControllerBase
    {
        private readonly IPatientService _services;

        public PatientController(IPatientService services)
        {
            _services = services;
        }

        // ADD PATIENT
        [HttpPost]
        public ActionResult AddPatient([FromBody] Patient patient)
        {
            int result = _services.AddPatient(patient);

            if (result > 0)
                return StatusCode(201, "Patient added successfully"); 

            return StatusCode(400, "Failed to add patient");
        }

        //  UPDATE PATIENT
        [HttpPut("{PatientId}")]
        public ActionResult UpdatePatient(int PatientId, [FromBody] Patient patient)
        {
            int result = _services.UpdatePatient(PatientId, patient);

            if (result > 0)
                return StatusCode(200, "Patient updated successfully");

            return StatusCode(404, "Patient not found");
        }

        // GET ALL PATIENTS
        
        [HttpGet]
        public IActionResult GetAllPatients()
        {
            var patients = _services.GetAllPatients();

            if (patients != null && patients.Any())
                return StatusCode(200, patients);

            return StatusCode(404, "No patients found");
        }

        // GET PATIENT BY ID
        [HttpGet("{PatientId}")]
        public IActionResult GetPatientByID(int PatientId)
        {
            var patient = _services.GetPatientById(PatientId);

            if (patient != null)
                return StatusCode(200, patient);

            return StatusCode(404, "Patient not found");
        }

        //  DEACTIVATE PATIENT
        [HttpPut("deactivate/{PatientId}")]
        public IActionResult DeactivePatient(int PatientId)
        {
            int result = _services.DeactivePatient(PatientId);

            if (result > 0)
                return StatusCode(200, "Patient deactivated successfully");

            return StatusCode(404, "Patient not found");
        }
    }
}