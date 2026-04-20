using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_35_EF_2.Entities
{
    namespace EventHubConsoleApp.Entities
    {
        public class Registration
        {
            public int AttendeeId { get; set; }
            public int EventId { get; set; }

            public string? NoteToOrganizer { get; set; }
            public DateTime RegisteredAt { get; set; }

            public Attendee Attendee { get; set; } = null!;
            public Event Event { get; set; } = null!;
        }
    }
}
