using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using Assignment1RoomBooking;

namespace BookingSystemTests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void ComputerLab_IsSuitable_FailsWhenNotEnoughWorkstations()
        {
            // Arrange
            var lab = new ComputerLab("LAB-01", "Computing Lab", 30, new List<string> { "projector" }, 15);
            var session = new TeachingSession(
                "Computer Science",
                20,
                new List<string> { "projector" },
                "2026-12-15",
                "10:00",
                "12:00");

            // Act
            bool result = lab.IsSuitable(session);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Room_IsSuitable_FailsWhenMissingRequiredEquipment()
        {
            // Arrange
            var room = new StandardRoom("R-01", "Classroom", 30, new List<string>() { "Projector" });
            var session = new TeachingSession(
                "Maths",
                15,
                new List<string> { "projector", "Whiteboard" },
                "2027-04-17",
                "15:00",
                "17:00");

            // Act
            bool result = room.IsSuitable(session);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Booking_OverlapsWith_ReturnsTrueForOverlappingTimes()
        {
            // Arrange
            var room = new StandardRoom("R-01", "Classroom", 30, new List<string>() { "Projector" });
            var existingSession = new TeachingSession(
                "Maths",
                15,
                new List<string> { "projector", "Whiteboard" },
                "2027-04-17",
                "15:00",
                "17:00");
            var existingBooking = new Booking(
                "BK-01",
                "R-01",
                existingSession);
            var requestedSession = new TeachingSession(
                "English",
                28,
                new List<string> { "projector", "Whiteboard" },
                "2027-04-17",
                "16:00",
                "18:00");

            // Act
            bool overlaps = existingBooking.OverlapsWith(requestedSession);

            // Assert
            Assert.IsTrue(overlaps);
        }

        [TestMethod]
        public void Booking_OverlapsWith_ReturnsFalseForBackToBackSessions()
        {
            // Arrange
            var room = new StandardRoom("R-01", "Classroom", 30, new List<string>() { "Projector" });
            var existingSession = new TeachingSession(
                "Maths",
                15,
                new List<string> { "projector", "Whiteboard" },
                "2027-04-17",
                "09:00",
                "11:00");
            var existingBooking = new Booking(
                "BK-01",
                "R-01",
                existingSession);
            var requestedSession = new TeachingSession(
                "English",
                28,
                new List<string> { "projector", "Whiteboard" },
                "2027-04-17",
                "11:00",
                "13:00");

            // Act
            bool overlaps = existingBooking.OverlapsWith(requestedSession);

            // Assert
            Assert.IsFalse(overlaps);
        }

        [TestMethod]
        public void BookingSystem_MakeBooking_PreventsDoubleBooking()
        {
            // Arrange
            //ensure clean bookings file
            if (System.IO.File.Exists("bookings.json"))
            {
                System.IO.File.Delete("bookings.json");
            }

            Database database = new Database();
            ActivityLogger logger = new ActivityLogger();
            BookingSystem system = new BookingSystem(database, logger);
            TeachingSession session = new TeachingSession(
                "Software Engineering",
                20,
                new List<string> { "Projector" },
                "2026-12-15",
                "14:00",
                "16:00"
            );

            // Act
            bool firstAttempt = system.MakeBooking("R101", session);
            bool secondAttempt = system.MakeBooking("R101", session);

            // Assert
            Assert.IsTrue(firstAttempt);
            Assert.IsFalse(secondAttempt);
        }
    }
}
