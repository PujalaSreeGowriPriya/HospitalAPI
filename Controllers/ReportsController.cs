using HospitalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IReportsServices _reportsService;
        public ReportsController(IReportsServices reportsService)
        {
            _reportsService = reportsService;
        }
        [HttpGet]
        public IActionResult GetAppointmentReports()
        {
            var reports = _reportsService.GetAppointmentReports();
            if (reports != null)
                return StatusCode(200, reports);
            else
                return StatusCode(500, "An error occurred while fetching the reports");
        }

        [HttpGet("DoctorsWithMoreThan2Appointments")]
        public IActionResult GetDoctorsWithMoreThan2Appointments()
        {
            var reports = _reportsService.GetDoctorsWithMoreThan2Appointments();
            if (reports != null)
                return StatusCode(200, reports);
            else
                return StatusCode(500, "An error occurred while fetching the reports");
        }


        [HttpGet("RevenueBySpecialization")]
        public IActionResult GetRevenueBySpecialization()
        {
            var reports = _reportsService.GetRevenueBySpecialization();
            if (reports != null)
                return StatusCode(200, reports);
            else
                return StatusCode(500, "An error occurred while fetching the reports");
        }

        [HttpGet("DuplicateAppointments")]
        public IActionResult GetDuplicateAppointmentsReports()
        {
            var reports = _reportsService.GetDuplicateAppointmentsReports();
            if (reports != null)
                return StatusCode(200, reports);
            else
                return StatusCode(500, "An error occurred while fetching the reports");
        }

        [HttpGet("7DaysAppointments")]
        public IActionResult Get7DaysAppointmentsReport()
        {
            var reports = _reportsService.Get7DaysAppointmentsReport();
            if (reports != null)
                return StatusCode(200, reports);
            else
                return StatusCode(500, "An error occurred while fetching the reports");
        }
    }
}
