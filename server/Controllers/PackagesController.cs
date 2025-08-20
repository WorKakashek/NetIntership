using Microsoft.AspNetCore.Mvc;
using Server.DTOs;
using Server.Models;
using Server.Services;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PackagesController : ControllerBase
    {
        private readonly IPackageService _service;
        public PackagesController(IPackageService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PackageListItemDto>>> List([FromQuery] string? tracking, [FromQuery] PackageStatus? status)
        {
            var (items, total) = await _service.GetListAsync(tracking, status);
            Response.Headers.Append("X-Total-Count", total.ToString());
            return Ok(items);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<PackageDetailsDto>> Details(Guid id)
        {
            var dto = await _service.GetDetailsAsync(id);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<CreatePackageResponse>> Create([FromBody] CreatePackageRequest request)
        {
            var result = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(Details), new { id = result.Id }, result);
        }

        [HttpPost("{id:guid}/status")]
        public async Task<ActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusRequest request)
        {
            var ok = await _service.UpdateStatusAsync(id, request.NewStatus);
            if (!ok) return BadRequest(new { message = "Invalid status transition or package not found." });
            return NoContent();
        }

        [HttpGet("allowed-transitions")]
        public ActionResult<IEnumerable<object>> AllowedTransitions()
        {
            var map = Enum.GetValues<PackageStatus>()
                .ToDictionary(s => s.ToString(), s => _service.GetAllowedTransitions(s).Select(x => x.ToString()));
            return Ok(map);
        }
    }
}