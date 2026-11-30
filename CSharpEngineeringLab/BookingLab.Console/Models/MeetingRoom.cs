using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingLab.Console.Models
{
    public class MeetingRoom
    {
        // Meeting room ID e.g.: R001
        public string Id { get; set; }
        // Meeting room appointment collection
        public HashSet<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
    }
}
