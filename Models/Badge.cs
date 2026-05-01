using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_EF02.Models
{
    public class Badge
    {
        public int Id { get; set; }
        public string BadgeNumber { get; set; }
        public DateTime IssuedDate { get; set; }
        public Tier Tier { get; set; }
        

        [ForeignKey(nameof(Attendee))]
        public int AttendeeId { get; set; }

        [Required]
        public virtual Attendee Attendee { get; set; }
    }
}
