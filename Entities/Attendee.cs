using Azure;
using G_NET_35_EF_2.Entities.EventHubConsoleApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_35_EF_2.Entities
{
    public class Attendee
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;

        public Address HomeAddress { get; set; } = new Address();

        public Badge? Badge { get; set; }

        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
