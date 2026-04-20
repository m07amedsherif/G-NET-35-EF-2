using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_35_EF_2.Entities
{
    public enum BadgeTier
    {
        Standard = 1,
        VIP = 2
    }
    public class Badge
    {
        public int Id { get; set; }

        [Required]
        public int BadgeNumber { get; set; }

        public DateTime IssuedOn { get; set; }

        [Required]
        public BadgeTier Tier { get; set; }

        [ForeignKey(nameof(Attendee))]
        public int AttendeeId { get; set; }

        public Attendee Attendee { get; set; } = null!;
    }
}
