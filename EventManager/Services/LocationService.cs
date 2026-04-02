using Microsoft.EntityFrameworkCore;
using EventManager.Data;               
using EventManager.Models;   
public class LocationService
{
    private readonly AppDbContext _context;

    public LocationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Location>> GetAll() =>
        await _context.Locations.ToListAsync();

    public async Task<Location?> Get(int id) =>
        await _context.Locations.FindAsync(id);

    public async Task<Location> Create(Location loc)
    {
        _context.Locations.Add(loc);
        await _context.SaveChangesAsync();
        return loc;
    }

    public async Task<bool> Update(int id, Location updated)
    {
        var loc = await _context.Locations.FindAsync(id);
        if (loc == null) return false;

        loc.Name = updated.Name;
        loc.City = updated.City;
        loc.Details = updated.Details;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int id)
    {
        var loc = await _context.Locations.FindAsync(id);
        if (loc == null) return false;

        _context.Locations.Remove(loc);
        await _context.SaveChangesAsync();
        return true;
    }
}