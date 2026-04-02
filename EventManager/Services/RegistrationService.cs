using Microsoft.EntityFrameworkCore;
using EventManager.Data;
using EventManager.Models;

namespace EventManager.Services;

public class RegistrationService
{
    private readonly AppDbContext _context;
    public RegistrationService(AppDbContext context) => _context = context;

    public async Task<string> Register(int eventId, int attendeeId)
    {
        var exists = await _context.Registrations
            .AnyAsync(r => r.EventId == eventId && r.AttendeeId == attendeeId);
        if (exists) return "Already registered";

        var reg = new Registration
        {
            EventId = eventId,
            AttendeeId = attendeeId,
            RegisteredAtUtc = DateTime.UtcNow
        };

        _context.Registrations.Add(reg);
        await _context.SaveChangesAsync();
        return "Registered";
    }

    public async Task<List<Attendee>> GetEventAttendees(int eventId)
    {
        return await _context.Registrations
            .Where(r => r.EventId == eventId)
            .Select(r => r.Attendee)
            .ToListAsync();
    }
}