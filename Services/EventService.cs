using EventEase.Models;

namespace EventEase.Services;

public sealed class EventService
{
    private readonly List<EventInfo> _events = new()
    {
        new EventInfo
        {
            Id = 1,
            Name = "Tech Leadership Summit",
            Date = DateTime.Today.AddDays(14),
            Location = "Seattle, WA",
        },
        new EventInfo
        {
            Id = 2,
            Name = "Spring Networking Mixer",
            Date = DateTime.Today.AddDays(30),
            Location = "Austin, TX",
        },
        new EventInfo
        {
            Id = 3,
            Name = "Product Launch Showcase",
            Date = DateTime.Today.AddDays(45),
            Location = "New York, NY",
        },
    };

    public ICollection<EventInfo> GetEvents() => _events;

    public EventInfo? GetById(int id) => _events.FirstOrDefault(e => e.Id == id);
}
