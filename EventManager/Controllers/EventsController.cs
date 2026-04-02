using Microsoft.AspNetCore.Mvc;
using EventManager.Models;
using EventManager.Services;

namespace EventManager.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly EventService _service;
    public EventsController(EventService service) => _service = service;

    [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());
    [HttpGet("{id}")] public async Task<IActionResult> Get(int id)
    {
        var ev = await _service.Get(id);
        if (ev == null) return NotFound();
        return Ok(ev);
    }
    [HttpPost] public async Task<IActionResult> Create(Event e)
    {
        var result = await _service.Create(e);
        return result is Event ? Ok(result) : BadRequest(result);
    }
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id)
    {
        var ok = await _service.Delete(id);
        return ok ? NoContent() : NotFound();
    }
}