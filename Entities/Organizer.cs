using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_35_EF_2.Entities
{
    public class Organizer
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        [MaxLength(200)]
        public string? CompanyName { get; set; }

        public Boolean IsVerified { get; set; } = false;

        public OrganizerProfile Profile { get; set; }

        public virtual ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
