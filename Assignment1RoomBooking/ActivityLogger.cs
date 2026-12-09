using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1RoomBooking
{
    public class ActivityLogger
    {
        private string _logFilePath = "booking_log.txt";
        public void LogEvent(string message)
        {
            try
            {
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
                File.AppendAllText(_logFilePath, message + Environment.NewLine);
            }
            catch(Exception ex)
            {
                Console.WriteLine($"error involving log file ({ex.Message})");
            }
        }
    }
}
