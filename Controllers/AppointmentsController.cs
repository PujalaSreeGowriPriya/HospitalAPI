using HospitalAPI.Models;
using HospitalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
         }

        //Booking an appointment 
        [HttpPost]
        public IActionResult BookAppointment([FromBody] BookAppointment appointment)
        {
            int result = _appointmentService.BookAppointment(appointment);
            if (result == 1)
            {
                return StatusCode(200, "Appointment booked successfully.");
            }
            else if (result == -1)
            {
                return StatusCode(404, "Doctor is not available at the selected time.");
            }
            else
            {
                return StatusCode(500, "An error occurred while booking the appointment.");
            }
        }
        //Canceling an appointment
        [HttpPut("Cancel")]
        public IActionResult CancelAppointment(int AppointmentId)
        {
            int result = _appointmentService.CancelAppointment(AppointmentId);
            if (result == 1)
            {
                return StatusCode(200, "Appointment canceled successfully.");
            }
            else
            {
                return StatusCode(500, "An error occurred while canceling the appointment.");
            }
        }
        //Completing an appointment
        [HttpPut("Complete")]
        public IActionResult CompleteAppointment(int AppointmentId) {
            int result = _appointmentService.CompleteAppointment(AppointmentId);
            if (result == 1)
            {
                return StatusCode(200, "Appointment Completed Successfully");
            }
            else
            {
                return StatusCode(500, "An error occurred while cancelling the appointment");
            }

        }
        //Getting upcoming appointments
        [HttpGet("Upcoming")]
        public IActionResult GetUpcomingAppointments()
        {
            var appointments = _appointmentService.GetUpcomingAppointments();
            if (appointments != null)
                return StatusCode(200, appointments);
            else
            {
                return StatusCode(404, "No upcoming appointments found.");
            }
        }

        //Getting appointments by doctor
        [HttpGet("GetAppointmentsByDoctor")]
        public IActionResult GetAppointmentsByDoctor(int DoctorId)
        {
            var appointments = _appointmentService.GetAppointmentsByDoctor(DoctorId);
            if (appointments != null)
                return StatusCode(200, appointments);
            else
            {
                return StatusCode(404, "No appointments found for the specified doctor.");
            }
        }

        //Getting all appointments
        [HttpGet]
        public IActionResult GetAllAppointements()
        {
            var appointments = _appointmentService.GetAllAppointements();
            if (appointments != null)
                return StatusCode(200, appointments);
            else
            {
                return StatusCode(404, "No appointments found.");
            }
        }
        }
}
