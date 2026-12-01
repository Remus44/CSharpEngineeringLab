using BookingLab.Console.Models;
using BookingLab.Console.Services;
using BookingLab.Console.Utilities;

// Create a few MeetingRooms
HashSet<MeetingRoom> meetingRooms = new HashSet<MeetingRoom>{
    new MeetingRoom { Id = "R001", Appointments = new HashSet<Appointment>() },
    new MeetingRoom { Id = "R002", Appointments = new HashSet<Appointment>() },
    new MeetingRoom { Id = "R003", Appointments = new HashSet<Appointment>() }};

string choice;

BookingService bookingService = new BookingService();
User? currentUser = null;
try
{
    do
    {
        Console.Clear();        
        Console.WriteLine("Please login to use the booking application!");
        currentUser = SetUser();
    } while (currentUser == null || string.IsNullOrEmpty(currentUser.Name) || string.IsNullOrEmpty(currentUser.Email));

    do
    {
        Console.Clear();
        Console.WriteLine("user: " + currentUser?.Name + " === e-mail:" + currentUser?.Email);
        Console.WriteLine();
        Console.WriteLine("=== Booking Menu ===");
        Console.WriteLine("1. Book an appointment");
        Console.WriteLine("2. List user appointments");
        Console.WriteLine("3. Delete appointment");
        Console.WriteLine();
        Console.WriteLine("0. Quit");
        Console.WriteLine("9. Switch user");
        Console.Write("\nYour choice: ");

        choice = Console.ReadLine() ?? "0";

        switch (choice)
        {
            case "1":
                string selectedMeetingRoom = SelectMeetingRoom(meetingRooms);
                if (!string.IsNullOrEmpty(selectedMeetingRoom))
                {
                    Appointment? appointment = CreateAppointment(currentUser.Email, selectedMeetingRoom);
                    if (appointment != null)
                    {
                        bool isCreated = bookingService.MakeReservation(
                            currentUser,
                            meetingRooms.First(m => m.Id.Equals(selectedMeetingRoom, StringComparison.Ordinal)),
                            appointment);

                        if (isCreated)
                        {
                            Console.WriteLine("Reservation created!");
                        }
                        else
                        {
                            Console.WriteLine("Failed to create reservation!");
                        }
                    }
                }
                break;
            case "2":
                ListAppointments(bookingService.GetAppointments(currentUser.Email, meetingRooms), currentUser);
                break;
            case "3":
                DeleteAppointment(bookingService, currentUser, meetingRooms);
                break;
            case "9":
                do
                {
                    Console.Clear();                   
                    Console.WriteLine("Switching user:");
                    currentUser = SetUser();
                }
                while (currentUser == null || string.IsNullOrEmpty(currentUser.Name) || string.IsNullOrEmpty(currentUser.Email));
                break;
            case "0":
                Console.WriteLine("Exit!");
                break;
            default:
                Console.WriteLine("Not a valid option. Try again.");
                break;
        }

        if (choice != "0")
        {
            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

    } while (choice != "0");
}
catch (Exception e)
{
    Console.WriteLine("Critical program error: ");
    Console.WriteLine(e.Message);
}

static User? SetUser()
{
    User? user = new User();
    Console.WriteLine("Enter your name:");
    user.Name = Console.ReadLine() ?? string.Empty;
    Console.WriteLine("Enter your e-mail:");
    user.Email = Console.ReadLine() ?? string.Empty;
    if (user.Name == string.Empty || !EmailValidator.IsValidEmail(user.Email))
    {
        Console.WriteLine("Invalid name or e-mail address!");
        Console.WriteLine("\nPress any key to return...");
        Console.ReadKey();
        return null;
    }
    return user;
}

static string SelectMeetingRoom(HashSet<MeetingRoom> meetingRooms)
{
    Console.Clear();
    Console.WriteLine("Meeting rooms available: ");
    string meetingRoomId;
    List<string> meetingRoomIds = new List<string>();
    foreach (var meetingRoom in meetingRooms)
    {
        Console.WriteLine(meetingRoom.Id);
        meetingRoomIds.Add(meetingRoom.Id);
    }

    Console.WriteLine("Select a meeting room:");
    meetingRoomId = Console.ReadLine();
    if (!meetingRoomIds.Contains(meetingRoomId))
    {
        Console.WriteLine("Invalid meeting room!");
        return string.Empty;
    }
    return meetingRoomId;


    //bool stop = false;
    //do
    //{
    //    Console.Clear();
    //    Console.WriteLine("Meeting rooms available: ");
    //    string meetingRoomId;
    //    List<string> meetingRoomIds = new List<string>();
    //    foreach (var meetingRoom in meetingRooms)
    //    {
    //        Console.WriteLine(meetingRoom.Id);
    //        meetingRoomIds.Add(meetingRoom.Id);
    //    }

    //    Console.WriteLine("Select a meeting room:");
    //    meetingRoomId = Console.ReadLine();

    //    switch (meetingRoomId)

    //    if (!meetingRoomIds.Contains(meetingRoomId))
    //    {
    //        Console.WriteLine("Invalid meeting room!");
    //    }
    //}while (!stop);

}

static Appointment? CreateAppointment(string email, string meetingRoomId)
{
    Console.Clear();
    Appointment appointment = new Appointment();
    appointment.PersonEmail = email;

    Console.WriteLine("Enter year:");
    string year = Console.ReadLine() ?? string.Empty;

    Console.WriteLine("Enter month:");
    string month = Console.ReadLine() ?? string.Empty;

    Console.WriteLine("Enter day:");
    string day = Console.ReadLine() ?? string.Empty;

    Console.WriteLine("Enter starting hour:");
    string sHour = Console.ReadLine() ?? string.Empty;

    Console.WriteLine("Enter starting minutes:");
    string sMinutes = Console.ReadLine() ?? string.Empty;

    Console.WriteLine("Enter ending hour:");
    string eHour = Console.ReadLine() ?? string.Empty;

    Console.WriteLine("Enter ending minutes:");
    string eMinutes = Console.ReadLine() ?? string.Empty;

    try
    {
        appointment.StartTime = new DateTime(int.Parse(year), int.Parse(month), int.Parse(day), int.Parse(sHour), int.Parse(sMinutes), 0);
        appointment.EndTime = new DateTime(int.Parse(year), int.Parse(month), int.Parse(day), int.Parse(eHour), int.Parse(eMinutes), 0);
    }
    catch (Exception e)
    {
        Console.WriteLine("Invalid date format.");
        return null;
    }

    if (appointment.StartTime >= appointment.EndTime)
    {
        Console.WriteLine("Start time msut be sooner than end time!");
        return null;
    }

    return appointment;
}

static void ListAppointments(Dictionary<string, HashSet<Appointment>> meetings, User? user)
{
    Console.WriteLine("List of " + user.Name + " appointments:");
    Console.WriteLine();
    foreach (string id in meetings.Keys)
    {
        var currentRoomMeetings = meetings[id].ToList().OrderBy(m => m.StartTime);
        Console.WriteLine("Meetings in " + id + " meeting room:");
        foreach (var app in currentRoomMeetings)
        {
            Console.WriteLine("Id: " + app.Id + " / Start time: " + app.StartTime + " / End time: " + app.EndTime);
        }
        Console.WriteLine();
    }
}

static void DeleteAppointment(BookingService bookingService, User user, HashSet<MeetingRoom> meetingRooms)
{
    ListAppointments(bookingService.GetAppointments(user.Email, meetingRooms), user);
    Console.WriteLine();
    Console.WriteLine("Enter the Id of the meeting room you would like to delete from:");
    string meetingRoomId = Console.ReadLine() ?? string.Empty;
    if (string.IsNullOrEmpty(meetingRoomId) || !meetingRooms.Any(m => m.Id.Equals(meetingRoomId)))
    {
        Console.WriteLine("Invalid meeting room ID!");
        return;
    }

    Console.WriteLine();
    Console.WriteLine("Enter the Id of the appointment you would like to delete:");
    string idStr = Console.ReadLine() ?? string.Empty;
    int idNum;
    if (string.IsNullOrEmpty(idStr) || !int.TryParse(idStr, out idNum))
    {
        Console.WriteLine("Invalid ID!");
        return;
    }

    MeetingRoom? meetingRoom = meetingRooms.FirstOrDefault(m => m.Id.Equals(meetingRoomId) && (m.Appointments.Any(a => a.Id == idNum)));

    bool result = bookingService.DeleteAppointment(idNum, meetingRoom);
    if (result)
    {
        Console.WriteLine("Appointment " + idNum + " of meeting room " + meetingRoomId + " has been removed.");
    }
    else
    {
        Console.WriteLine("Failed to remove appointment " + idNum + " of meeting room " + meetingRoomId + "!");
    }
}
