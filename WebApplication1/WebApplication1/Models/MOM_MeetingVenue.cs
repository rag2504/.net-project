using System;
using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class MeetingVenue
    {
        public int MeetingVenueID { get; set; }
        public string MeetingVenueName { get; set; }

        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }

    }
}
