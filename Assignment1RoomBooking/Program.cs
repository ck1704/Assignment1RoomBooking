using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1RoomBooking
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //initialize database, populate with sample data if empty
            Database _database = new Database();
            ActivityLogger _logger = new ActivityLogger();
            BookingSystem _bookingSystem = new BookingSystem(_database, _logger);
            TeachingSession ts;
            string id;
            bool exit = false;

            while (!exit)
            {
                DisplayMenu();

                int choice = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        ShowRooms(_bookingSystem.GetAllRooms());
                        Console.ReadLine();
                        break;

                    case 2:
                        ts = PromptForTeachingSession();
                        Console.Write("Enter Room Id: ");
                        id = Console.ReadLine();
                        if (_bookingSystem.SearchRooms(id).Count == 0)
                        {
                            Console.WriteLine("Invalid room ID");
                            Console.ReadLine();
                        }
                        else
                        {
                            if (_bookingSystem.CheckSuitability(id, ts))
                            {
                                Console.WriteLine("This Room is suitable");
                            }
                            else
                            {
                                Console.WriteLine("This Room is not suitable");
                            }
                        }
                        break;
                    case 3:
                        ts = PromptForTeachingSession();
                        Console.Write("Enter Room Id: ");
                        id = Console.ReadLine();
                        if(_bookingSystem.SearchRooms(id).Count == 0)
                        {
                            Console.WriteLine("Invalid room ID");
                            Console.ReadLine();
                        }
                        else
                        {
                            if(_bookingSystem.MakeBooking(id, ts))
                            {
                                Console.WriteLine("Booking Confirmed!");
                            }
                            else
                            {
                                Console.WriteLine("Booking failed: room unavailable, unsuitable, or time clash");
                                Console.ReadLine();
                            }
                        }
                        break;
                    case 4:
                        Console.Write("Enter a Room name or ID");
                        string SearchTerm = Console.ReadLine();
                        List<Room> searchedRooms = _bookingSystem.SearchRooms(SearchTerm);
                        if(searchedRooms.Count == 0)
                        {
                            Console.WriteLine("No Results Found");
                        }
                        else
                        {
                            ShowRooms(searchedRooms);
                        }
                        Console.ReadLine();
                        break;
                    case 5: 
                        bool Ascending = true;
                        Console.WriteLine("Would you like to sort rooms by ascending capacity or descending? type 'd' to sort descending, leave blank to sort ascending.");
                        if (Console.ReadLine().ToLower() == "d")
                        {
                            Ascending = false;
                        }
                        ShowRooms(_bookingSystem.SortRoomsByCapacity(Ascending));
                        break;
                    case 6:
                        if(_bookingSystem.GetAllBookings().Count != 0)
                        {
                            ShowBookings(_bookingSystem.GetAllBookings());
                        }
                        else
                        {
                            Console.WriteLine("No Bookings found");
                        }
                        Console.ReadLine();
                        break;
                    case 7:
                        exit = true;
                        Console.WriteLine("Goodbye!");
                        _database.SaveData();
                        Console.ReadLine();
                        break;
                    default:
                        Console.WriteLine("Invalid Choice");
                        Console.WriteLine();
                        break;

                }
            }
        }

        private static void ShowBookings(List<Booking> bookings)
        {
            foreach(Booking booking in bookings)
            {
                Console.WriteLine("==========================");
                Console.WriteLine("Booking ID: " + booking.BookingId);
                Console.WriteLine("Room ID: " + booking.RoomId);
                Console.WriteLine("Module: " + booking.Session.ModuleName);
                Console.WriteLine("Date: " + booking.Session.Date.ToShortDateString());
                Console.WriteLine("Time: " + booking.Session.Start + " - " + booking.Session.End);
                Console.WriteLine("==========================");
            }
        }

        private static TeachingSession PromptForTeachingSession()
        {
            //1. module name
            string moduleName = "";
            while (string.IsNullOrWhiteSpace(moduleName))
            {
                Console.Write("Enter module name: ");
                moduleName = Console.ReadLine();
            }

            //2. Student Count
            int studentCount = 0;
            while(studentCount <= 0)
            {
                Console.Write("Enter number of students: ");
                int.TryParse(Console.ReadLine(), out studentCount);
            }

            //3. required equipment
            List<string> requiredEquipment = new List<string>();
            Console.Write("Enter required equipment (comma-separated, or press Enter for none): ");
            string equipmentInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(equipmentInput))
            {
                requiredEquipment = equipmentInput.Split(',').ToList();
            }

            //4. Date
            string Date;
            while (true)
            {
                Console.Write("Enter date (YYYY-MM-DD): ");
                Date = Console.ReadLine();
                if (DateTime.TryParse(Date, out DateTime parsed))
                { 
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid format");
                    Console.ReadLine();
                }
            }

            //5. Start Time

            string Start;
            while (true)
            {
                Console.Write("Enter start time (HH:MM): ");
                Start = Console.ReadLine();
                if (TimeSpan.TryParse(Start, out TimeSpan parsed))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid format");
                    Console.ReadLine();
                }
            }

            //finish time
            string End;
            while (true)
            {
                Console.Write("Enter End time (HH:MM): ");
                End = Console.ReadLine();
                if (TimeSpan.TryParse(End, out TimeSpan parsed))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid format");
                    Console.ReadLine();
                }
            }

            return new TeachingSession(moduleName, studentCount, requiredEquipment, Date, Start, End);
        }

        private static void ShowRooms(List<Room> r)
        {
            foreach (Room room in r)
            {
                Console.WriteLine("==========================");
                Console.WriteLine("ID: " + room.Id);
                Console.WriteLine("Name: " + room.Name);
                Console.WriteLine("Capacity: " + room.Capacity);
                ListEquipment(room.AvailableEquipment);
                Console.WriteLine("==========================");
                Console.WriteLine();
            }
        }

        //formats equipment for display in option 1
        private static void ListEquipment(List<string> availableEquipment)
        { 
            var sb = new StringBuilder("Equipment: |");
            foreach (string item in availableEquipment)
            {
                sb.Append(item + "|");
            }
            Console.WriteLine(sb.ToString());
        }

        private static void DisplayMenu()
        {
            Console.WriteLine("Room Booking System");
            Console.WriteLine("===================");
            Console.WriteLine();
            Console.WriteLine("Options:");
            Console.WriteLine("==============================");
            Console.WriteLine("1. View All Rooms");
            Console.WriteLine("2. Check Room Suitability");
            Console.WriteLine("3. Create Booking");
            Console.WriteLine("4. Search Rooms (By ID or Name");
            Console.WriteLine("5. Sort Rooms (By Capacity)");
            Console.WriteLine("6: View All Bookings");
            Console.WriteLine("7: Exit System");
            Console.WriteLine("==============================");
            Console.WriteLine();
            Console.WriteLine("Choose an option");
        }
    }
}
