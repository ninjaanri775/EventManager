using Microsoft.EntityFrameworkCore;
using EventManager.Data;
using EventManager.Models;

namespace EventManager.Services;

public class EventService
{
    private readonly AppDbContext _context;
    public EventService(AppDbContext context) => _context = context;

    public async Task<List<Event>> GetAll() =>
        await _context.Events
            .Include(e => e.Location)
            .Include(e => e.Registrations)
            .ThenInclude(r => r.Attendee!)
            .ToListAsync();
    public async Task<Event?> Get(int id) =>
        await _context.Events.Include(e => e.Location)
            .Include(e => e.Registrations)
            .ThenInclude(r => r.Attendee)
            .FirstOrDefaultAsync(e => e.Id == id);

    public async Task<object> Create(Event e)
    {
        if (e.EndDateTime <= e.StartDateTime)
            return "EndDateTime must be after StartDateTime";

        var location = await _context.Locations.FindAsync(e.LocationId);
        if (location == null) return "Location does not exist";

        _context.Events.Add(e);
        await _context.SaveChangesAsync();
        return e;
    }

    public async Task<bool> Delete(int id)
    {
        var ev = await _context.Events.FindAsync(id);
        if (ev == null) return false;

        _context.Events.Remove(ev);
        await _context.SaveChangesAsync();
        return true;
    }
}