using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1RoomBooking
{
    public class Booking
    {
        public string BookingId { get; set; }
        public string RoomId { get; set; }

        public TeachingSession Session { get; set; }

        public Booking(string bookingId, string roomId, TeachingSession session)
        {
            BookingId = bookingId;
            RoomId = roomId;
            Session = session;
        }

        public Booking() { }

        public bool OverlapsWith(TeachingSession requestedSession)
        {
            if (requestedSession == null || Session.Date != requestedSession.Date) return false;
            return (Session.Start < requestedSession.End &&  Session.End > requestedSession.Start);
        }
    }
}
