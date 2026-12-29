using Microsoft.AspNetCore.Mvc;
using TravelApprovalSystem.DTOs;
using TravelApprovalSystem.Services;

namespace TravelApprovalSystem.Controllers
{
    [Route("api/approvals")]
    [ApiController]
    public class ApprovalController : ControllerBase
    {
        private readonly ApprovalService _service;

        public ApprovalController(ApprovalService service)
        {
            _service = service;
        }

        // Get all travel requests
        [HttpGet("all")]
        public IActionResult GetAllRequests()
        {
            return Ok(_service.GetAllRequests());
        }


        // Get only pending requests
        [HttpGet("pending")]
        public IActionResult Pending()
        {
            return Ok(_service.GetPendingRequests());
        }


        // Approve a travel request
        [HttpPost("{id}/approve")]
        public IActionResult Approve(int id, ApprovalDto dto)
        {
            var result = _service.Approve(id, dto);
            return Ok(new
            {
                success = true,
                message = result
            });
        }


        // Rejected a travel request
        [HttpPost("{id}/reject")]
        public IActionResult Reject(int id, ApprovalDto dto)
        {
            var result = _service.Reject(id, dto);
            return Ok(new
            {
                success = true,
                message = result
            });
        }


        // Approval/Rejected Comments
        [HttpGet("comments/{requestId}")]
        public IActionResult GetCommentsByRequestId(int requestId)
        {
            var result =_service.GetCommentsByRequestId(requestId);

            if (result == null)
            {
                return NotFound("Comments not found");
            }
            return Ok(result);
        }
    }
}