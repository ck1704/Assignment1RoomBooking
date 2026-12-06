using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace Assignment1RoomBooking
{
    public class TeachingSession
    {
        public string ModuleName { get; set; }
        public int StudentCount { get; set; }
        public List<string> RequiredEquipment { get; set; }
        public DateTime Date {  get; set; }
        public TimeSpan Start {  get; set; }
        public TimeSpan End { get; set; }

        private string[] validFormats = { "yyyy-MM-dd", "dd/MM/yyyy", "d MMM yyyy" };

        //initial comstructor
        protected TeachingSession(string moduleName, int studentCount, List<string> requiredEquipment, string date, string start, string end)
        {
            ModuleName = moduleName;
            StudentCount = studentCount;
            RequiredEquipment = requiredEquipment;
            if(DateTime.TryParseExact(date, validFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
            {
                Date = result.Date;
            }

            Start = TimeSpan.Parse(start);
            End = TimeSpan.Parse(end);
        }

        //json constructor
        protected TeachingSession() { }
    }
}
