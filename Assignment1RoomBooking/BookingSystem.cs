using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1RoomBooking
{
    public class BookingSystem
    {
        private readonly Database _database;
        private readonly ActivityLogger _logger; //private logger field


        public BookingSystem(Database d, ActivityLogger l)
        {
            _database = d ?? throw new ArgumentNullException(nameof(d));
            _logger = l ?? throw new ArgumentNullException(nameof(l));
        }

        public List<Room> GetAllRooms()
        {
            return _database.GetRooms();
        }

        public List<Booking> GetAllBookings()
        {
            return _database.GetBookings();
        }

        //search for room by id or name
        public List<Room> SearchRooms( string sTerm)
        {
            sTerm = sTerm.ToLower();
            List<Room> matches = new List<Room>();
            
            if(string.IsNullOrWhiteSpace(sTerm)) return matches;

            foreach(Room room in _database.GetRooms())
            {
                bool IdMatches = room.Id.ToLower().Contains(sTerm);
                bool NameMatches = room.Name.ToLower().Contains(sTerm);

                if(IdMatches || NameMatches)
                {
                    matches.Add(room);
                }
            }

            return matches;
        }

        //Sort rooms by Capacity
        public List<Room> SortRoomsByCapacity(bool ascending = true)
        {
            List<Room> sorted = new List<Room>(_database.GetRooms());

            sorted.Sort((roomA, roomB) => ascending
                ? roomA.Capacity.CompareTo(roomB.Capacity)
                : roomB.Capacity.CompareTo(roomA.Capacity));

            return sorted;
        }

        //check if specific room meets session requirements
        public bool CheckSuitability(string roomID, TeachingSession session)
        {
            Room room = _database.GetRoomByID(roomID);
            if(room == null || session == null) return false;

            return room.IsSuitable(session);
        }

        //validate suitability and time conflicts, then save to database
        public bool MakeBooking(string roomID, TeachingSession session)
        {
            Room room = _database.GetRoomByID(roomID);
            if (room == null || session == null)
            {
                _logger.LogEvent("Failed booking attempt: invalid room ID or session.");
                return false;
            }

            //1. check capacity equipment and room type
            if (!room.IsSuitable(session))
            {
                _logger.LogEvent($"Failed booking for room {roomID}: room unsuitable for {session.ModuleName}.");
                return false;
            }

            //2. check all existing bookings for this room to ensure no overlap
            foreach (Booking existBooking in _database.GetBookings())
                if (existBooking.RoomId.Equals(roomID, StringComparison.OrdinalIgnoreCase)) // only check bookings for this room
                    if (existBooking.OverlapsWith(session))
                    {
                        _logger.LogEvent($"Failed booking for room {roomID}: time clash on {session.Date}.");
                        return false; //conflict found;
                    }

            //3. all checks passed, create and save booking
            string bookingID = "BK-" + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();
            Booking newBooking = new Booking(bookingID, roomID, session);
            if (_database.AddBooking(newBooking))
            {
                _logger.LogEvent($"Booking {bookingID} confirmed for {session.ModuleName} in room {roomID}.");
                return true;
            }

            return false;
        }
    }
}
