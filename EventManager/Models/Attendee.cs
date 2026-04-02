namespace EventManager.Models;

public class Attendee
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public List<Registration> Registrations { get; set; } = new();
}