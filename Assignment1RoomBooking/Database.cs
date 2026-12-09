using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1RoomBooking
{
    public class Database
    {
        private List<Room> _rooms = new List<Room>();
        private List<Booking> _bookings = new List<Booking>();

        public Database()
        {

        }

        //used for test data
        private void SeedSampleData()
        {
            _rooms.Add(new StandardRoom("R101", "North Seminar Room", 30, new List<string> { "Projector", "Whiteboard" }));
            _rooms.Add(new ComputerLab("LAB-01", "Computing Lab A", 25, new List<string> { "Projector", "Visual Studio" }, 25));
            _rooms.Add(new LectureTheatre("LT-01", "Main Auditorium", 150, new List<string> { "Projector", "Dual Screens" }, true));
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
            return true;
        }

        internal void CheckAndSeed()
        {
            if (_rooms.Count == 0) SeedSampleData();
        }
    }
}
