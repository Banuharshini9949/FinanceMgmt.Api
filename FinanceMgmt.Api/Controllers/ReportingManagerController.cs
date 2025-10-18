using FinanceMgmt.Api.Models;
using FinanceMgmt.Api.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace FinanceMgmt.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportingManagerController : ControllerBase
    {
        private readonly IReportingManagerService _service;

        public ReportingManagerController(IReportingManagerService service)
        {
            _service = service;
        }

        [HttpGet("{managerId}/requests")]
        public async Task<IActionResult> GetRequests(int managerId)
        {
            var requests = await _service.GetRequestsByManagerAsync(managerId);
            return Ok(requests);
        }

        [HttpGet("{managerId}/summary")]
        public async Task<IActionResult> GetSummary(int managerId)
        {
            var summary = await _service.GetSummaryAsync(managerId);
            return Ok(summary);
        }

        [HttpPost("{requestId}/approve")]
        public async Task<IActionResult> Approve(int requestId)
        {
            var result = await _service.ApproveRequestAsync(requestId);
            return result ? Ok("Request Approved") : NotFound("Request not found");
        }

        [HttpPost("{requestId}/reject")]
        public async Task<IActionResult> Reject(int requestId)
        {
            var result = await _service.RejectRequestAsync(requestId);
            return result ? Ok("Request Rejected") : NotFound("Request not found");
        }
    }
}

