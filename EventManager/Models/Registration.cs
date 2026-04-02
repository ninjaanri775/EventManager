namespace EventManager.Models;

public class Registration
{
    public int EventId { get; set; }
    public Event Event { get; set; } = null!; 

    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; } = null!;

    public DateTime RegisteredAtUtc { get; set; }
}