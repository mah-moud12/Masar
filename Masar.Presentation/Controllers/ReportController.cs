using Masar.Services_Abstraction;
using Masar.Shared.Enums;
using Masar.Shared.Report;
using Microsoft.AspNetCore.Mvc;

namespace Masar.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly IReportServices _reportServices;

        public ReportController(IReportServices reportServices)
        {
            _reportServices = reportServices;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllReports([FromQuery] ReportStatus? status)
        {
            var reports = await _reportServices.GetAllReportsAsync(status);
            return Ok(reports);
        }

        [HttpGet("user/{endUserId}")]
        public async Task<IActionResult> GetReportsByEndUser(int endUserId, [FromQuery] ReportStatus? status)
        {
            var reports = await _reportServices.GetReportsByEndUserAsync(endUserId, status);
            return Ok(reports);
        }

        [HttpGet("{reportId}")]
        public async Task<IActionResult> GetReportById(int reportId)
        {
            var report = await _reportServices.GetReportByIdAsync(reportId);
            return Ok(report);
        }

        [HttpPost("user/{userId}")]
        public async Task<IActionResult> CreateReport(int userId, [FromBody] ReportCreateDTO reportDTO)
        {
            var isCreated = await _reportServices.CreateReportAsync(userId, reportDTO);
            return Ok(new { success = isCreated });
        }

        [HttpGet("{reportId}/update-details")]
        public async Task<IActionResult> GetReportToUpdate(int reportId)
        {
            var reportUpdateDto = await _reportServices.GetReportToUpdate(reportId);
            return Ok(reportUpdateDto);
        }

        [HttpPut("{reportId}/status/admin/{adminId}")]
        public async Task<IActionResult> UpdateReportStatus(int reportId, [FromBody] ReportUpdateDTO updateDto, int adminId)
        {
            var isUpdated = await _reportServices.UpdateReportStatusAsync(reportId, updateDto, adminId);
            return Ok(new { success = isUpdated });
        }

        [HttpPut("{reportId}/reject")]
        public async Task<IActionResult> RejectReport(int reportId)
        {
            var isRejected = await _reportServices.RejectReportAsync(reportId);
            return Ok(new { success = isRejected });
        }
    }
}