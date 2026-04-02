using Microsoft.AspNetCore.Mvc;
using EventManager.Services;

namespace EventManager.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegistrationsController : ControllerBase
{
    private readonly RegistrationService _service;
    public RegistrationsController(RegistrationService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegistrationDto dto)
    {
        var result = await _service.Register(dto.EventId, dto.AttendeeId);
        return Ok(result);
    }

    [HttpGet("event/{eventId}/attendees")]
    public async Task<IActionResult> GetAttendees(int eventId)
    {
        var attendees = await _service.GetEventAttendees(eventId);
        return Ok(attendees);
    }
}

public class RegistrationDto
{
    public int EventId { get; set; }
    public int AttendeeId { get; set; }
}