using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_EF02.Models
{
    public class Organizer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? CompanyName { get; set; }
        public bool VerifiedStatus { get; set; }
        public string? Biography { get; set; }
        public string? WebsiteURL { get; set; }
        public string? LogoURL { get; set; }


        // event - organizer ( M - 1)
        public ICollection<Event> Events { get; set; }
        


    }
}
