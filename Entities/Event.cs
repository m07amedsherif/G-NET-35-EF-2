using G_NET_35_EF_2.Entities.EventHubConsoleApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_35_EF_2.Entities
{
    public class Event
    {
        public int Id { get; set; }

        public int OrganizerId { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxAttendees { get; set; }

        // Self-referencing relationship for sessions
        public int? ParentEventId { get; set; }
        public Event? ParentEvent { get; set; }
        public ICollection<Event> Sessions { get; set; } = new List<Event>();

        public Organizer Organizer { get; set; } = null!;
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

    }
}
