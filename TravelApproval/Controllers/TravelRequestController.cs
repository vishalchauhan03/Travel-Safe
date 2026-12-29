using Microsoft.AspNetCore.Mvc;
using TravelApprovalSystem.DTOs;
using TravelApprovalSystem.Services;

namespace TravelApprovalSystem.Controllers
{
    [Route("api/travelrequests")]
    [ApiController]
    public class TravelRequestController : ControllerBase
    {
        private readonly TravelRequestService _service;

        public TravelRequestController(TravelRequestService service)
        {
            _service = service;
        }

        // Get all travel requests
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }


        // Get request by ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(_service.GetById(id));
        }


        // Create new travel request
        [HttpPost]
        public IActionResult Create(TravelRequestDto dto)
        {
            return Ok(_service.Create(dto));
        }


        // Update travel request
        [HttpPut("{id}")]
        public IActionResult Update(int id, TravelRequestDto dto)
        {
            return Ok(_service.Update(id, dto));
        }


        // Delete travel request
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _service.Delete(id);
            return Ok(new
            {
                success = true,
                message = result
            });
        }
    }
}