using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_35_EF_2.Entities
{
    public class OrganizerProfile
    {
        public int OrganizerId { get; set; }   
        public string? Biography { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? LogoPath { get; set; }

        public Organizer Organizer { get; set; }
    }
}
