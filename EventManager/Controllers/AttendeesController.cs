using Microsoft.AspNetCore.Mvc;
using EventManager.Data;
using EventManager.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttendeesController : ControllerBase
{
    private readonly AppDbContext _context;
    public AttendeesController(AppDbContext context) => _context = context;

    [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _context.Attendees.ToListAsync());
    [HttpPost] public async Task<IActionResult> Create(Attendee attendee)
    {
        _context.Attendees.Add(attendee);
        await _context.SaveChangesAsync();
        return Ok(attendee);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var a = await _context.Attendees.FindAsync(id);
        if (a == null) return NotFound();
        _context.Attendees.Remove(a);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}