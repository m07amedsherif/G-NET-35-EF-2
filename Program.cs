using EventHubConsoleApp;
using G_NET_35_EF_2.Entities;
using G_NET_35_EF_2.Entities.EventHubConsoleApp.Entities;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlServer("Server=.;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True;")
    .Options;

using var context = new AppDbContext(options);

// Create database if it does not exist
context.Database.EnsureCreated();

// Seed sample data
if (!context.Organizers.Any())
{
    var organizer = new Organizer
    {
        Name = "Mohamed Sherif",
        CompanyName = "TechNova",
        IsVerified = true,
        Profile = new OrganizerProfile
        {
            Biography = "Organizer of tech conferences and workshops.",
            WebsiteUrl = "https://technova.com",
            LogoPath = "/logos/technova.png"
        }
    };

    var mainEvent = new Event
    {
        Title = "Tech Conference 2026",
        Description = "Annual technology conference.",
        StartDate = new DateTime(2026, 6, 10, 9, 0, 0),
        EndDate = new DateTime(2026, 6, 10, 18, 0, 0),
        MaxAttendees = 500,
        Organizer = organizer
    };

    var session1 = new Event
    {
        Title = "AI Workshop",
        Description = "Hands-on AI breakout session.",
        StartDate = new DateTime(2026, 6, 10, 11, 0, 0),
        EndDate = new DateTime(2026, 6, 10, 13, 0, 0),
        MaxAttendees = 50,
        Organizer = organizer,
        ParentEvent = mainEvent
    };

    var attendee = new Attendee
    {
        FullName = "Sara Ahmed",
        Email = "sara@example.com",
        HomeAddress = new Address
        {
            Street = "12 Nile Street",
            City = "Cairo",
            Country = "Egypt",
            PostalCode = "11511"
        }
    };

    var registration = new Registration
    {
        Attendee = attendee,
        Event = mainEvent,
        NoteToOrganizer = "Looking forward to attending!",
        RegisteredAt = DateTime.Now
    };

    var badge = new Badge
    {
        BadgeNumber = 10001,
        IssuedOn = DateTime.Now,
        Tier = BadgeTier.Standard,
        Attendee = attendee
    };

    context.Add(organizer);
    context.Add(mainEvent);
    context.Add(session1);
    context.Add(attendee);
    context.Add(registration);
    context.Add(badge);

    context.SaveChanges();
}

Console.WriteLine("Database created and sample data inserted successfully.");