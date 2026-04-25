using G_NET_9_EF02.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_EF02
{
    internal class AppDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Create DB
            // Connection String
            optionsBuilder.UseSqlServer("Server=MAYS\\MSSQLSERVER1; Database=EFCore01; Trusted_Connection=True; TrustServerCertificate=True;")
        .EnableSensitiveDataLogging();
        }
       
        DbSet<Event> Events { get; set; }
        DbSet<Attendee> Attendees { get; set; }
        DbSet<Organizer> Organizers { get; set; }
        DbSet<Badge> Badges { get; set; }
        DbSet<Registration> Registrations { get; set; }
        //DbSet<Tier> Tiers { get; set; }
        
    }
}
