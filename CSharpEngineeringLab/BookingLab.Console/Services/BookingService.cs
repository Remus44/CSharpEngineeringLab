using BookingLab.Console.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingLab.Console.Services
{
    public class BookingService
    {
        public BookingService() { }

        public bool MakeReservation(User person, MeetingRoom meetingRoom, Appointment appointment)
        {
            // check person's already existing appointments
            var personAppointments = meetingRoom.Appointments.Where(a => a.PersonEmail.Equals(person.Email));
            var matchingAppointments = personAppointments.Count() > 0 ? personAppointments.Where(a => 
                a.StartTime.Equals(appointment.StartTime) &&
                a.EndTime.Equals(appointment.EndTime)) : null;

            // appointment already exists
            if (matchingAppointments != null && matchingAppointments.Any())
            {
                return false;
            }

            // check all appointments for overlap
            foreach (var app in meetingRoom.Appointments)
            {
                bool overlap = appointment.StartTime < app.EndTime && app.StartTime < appointment.EndTime;
                if (overlap)
                {
                    return false;
                }
            }

            // all clear, book the appointment
            meetingRoom.Appointments.Add(appointment);
            return true;
        }

        public Dictionary<string, HashSet<Appointment>> GetAppointments(string email, HashSet<MeetingRoom> meetingRooms)
        {
            Dictionary<string, HashSet<Appointment>> allMeetings = new Dictionary<string, HashSet<Appointment>>();
            foreach (var meetingRoom in meetingRooms)
            {
                var foundMeetings = meetingRoom.Appointments.Where(a => a.PersonEmail.Equals(email));
                if (foundMeetings.Any())
                {
                    allMeetings.Add(meetingRoom.Id, [.. foundMeetings]);
                }
            }
            return allMeetings;
        }
    }
}
