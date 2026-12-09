using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Assignment1RoomBooking
{
    public class Database
    {
        private List<Room> _rooms = new List<Room>();
        private List<Booking> _bookings = new List<Booking>();

        private readonly string _roomsFilePath = "rooms.json";

        private readonly string _bookingsFilePath = "bookings.json";

        public Database()
        {
            LoadData();
            SaveData();
        }

        //used for test data
        private void SeedSampleData()
        {
            _rooms.Add(new StandardRoom("R101", "North Seminar Room", 30, new List<string> { "Projector", "Whiteboard" }));
            _rooms.Add(new ComputerLab("LAB-01", "Computing Lab A", 25, new List<string> { "Projector", "Visual Studio" }, 25));
            _rooms.Add(new LectureTheatre("LT-01", "Main Auditorium", 150, new List<string> { "Projector", "Dual Screens" }, true));
            Console.WriteLine("Seeded using Sample Data");
        }

        public List<Room> GetRooms()
        {
            return _rooms;
        }

        public List<Booking> GetBookings()
        {
            return _bookings;
        }

        public Room GetRoomByID(string roomId)
        {
            foreach (Room room in _rooms)
            {
                if(room.Id.Equals(roomId, StringComparison.OrdinalIgnoreCase))
                {
                    return room;
                }
            }
            return null;
        }

        public bool AddBooking(Booking b)
        {
            if(b == null) return false;

            _bookings.Add(b);

            SaveData();
            return true;
        }

        // Save Data to Json
        public void SaveData()
        {
            try
            {
                string roomsJson = JsonConvert.SerializeObject(_rooms, Formatting.Indented);
                File.WriteAllText(_roomsFilePath, roomsJson);

                string bookingsJson = JsonConvert.SerializeObject(_bookings, Formatting.Indented);
                File.WriteAllText(_bookingsFilePath, bookingsJson);
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error saving data: {ex.Message}");
            }
        }

        //Load data from json
        public void LoadData()
        {
            //1. Load Rooms
            if(!File.Exists( _roomsFilePath))
            {
                SeedSampleData();
                SaveData();
                return;
            }

            try
            {
                string roomsJson = File.ReadAllText(_roomsFilePath);
                _rooms.Clear();

                //Parse array
                JArray roomArray = JArray.Parse(roomsJson);

                //assign correct subclasses
                foreach (JObject item in roomArray)
                {
                    //read RoomType property
                    string roomType = item["RoomType"]?.ToString();
                    Room r = null;
                    if(roomType == "StandardRoom")
                    {
                        r = item.ToObject<StandardRoom>();
                    }
                    else if(roomType == "ComputerLab")
                    {
                        r = item.ToObject<ComputerLab>();
                    }
                    else if(roomType == "LectureTheatre")
                    {
                        r = item.ToObject<LectureTheatre>();
                    }

                    _rooms.Add(r);
                }
            }

            catch(Exception ex)
            {
                Console.WriteLine($"Warning: Could not load rooms file ({ex.Message}). Loading defaults");
                _rooms.Clear();
                SeedSampleData();
            }

            //2. Load Bookings
            if (File.Exists(_bookingsFilePath))
            {
                try
                {
                    string bookingsJson = File.ReadAllText(_bookingsFilePath);
                    _bookings = JsonConvert.DeserializeObject<List<Booking>>(bookingsJson);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Warning: Could not load bookings file ({ex.Message}). Starting empty");
                    _bookings = new List<Booking>();
                }
            }
        }
    }
}
