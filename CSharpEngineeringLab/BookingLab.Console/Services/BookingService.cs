using BookingLab.Console.Models;
using BookingLab.Console.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
            var matchingAppointments = personAppointments.Any() ? personAppointments.Where(a => 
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

            // check for having a sooner end time compared to start time
            if (appointment.StartTime > appointment.EndTime)
            {
                return false;
            }

            // all clear, book the appointment
            //int id = Generator.GenerateID();
            //while (meetingRoom.Appointments.Any(a => a.Id == id))
            //{
            //    id = Generator.GenerateID();
            //}
            appointment.Guid = Guid.NewGuid().ToString();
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

        public bool DeleteAppointment(string id, MeetingRoom? meetingRoom, User user)
        {
            if (meetingRoom == null) 
            {
                return false; 
            }
            Appointment appointmentToRemove = meetingRoom.Appointments.First(a => a.Guid == id && a.PersonEmail.Equals(user.Email));
            if (appointmentToRemove == null)
            {
                return false;
            }
            meetingRoom.Appointments.Remove(appointmentToRemove);
            return true;
        }
    }
}
