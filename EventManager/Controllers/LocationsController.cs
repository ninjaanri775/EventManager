using Microsoft.AspNetCore.Mvc;    
using EventManager.Services;       
using EventManager.Models;         
using System.Threading.Tasks;    
using System.Collections.Generic;   

namespace EventManager.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocationsController : ControllerBase
{
    private readonly LocationService _service;

    public LocationsController(LocationService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(await _service.GetAll());

    [HttpPost]
    public async Task<IActionResult> Create(Location loc) =>
        Ok(await _service.Create(loc));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var loc = await _service.Get(id);
        if (loc == null) return NotFound();
        return Ok(loc);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Location updated)
    {
        var success = await _service.Update(id, updated);
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _service.Delete(id);
        if (!success) return NotFound();
        return NoContent();
    }
}