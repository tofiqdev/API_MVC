using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Models
{
    // Models/Event.cs
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime EventDate { get; set; }
        public string Location { get; set; }
        public int Capacity { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation property
        public ICollection<Attendee> Attendees { get; set; }
    }

   
}
