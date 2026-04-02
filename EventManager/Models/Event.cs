namespace EventManager.Models;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }

    public int LocationId { get; set; }
    public Location? Location { get; set; }  

    public List<Registration> Registrations { get; set; } = new();
}