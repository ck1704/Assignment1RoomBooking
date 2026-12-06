using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1RoomBooking
{
    public abstract class Room
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public List<string> AvailableEquipment { get; set; }

        //constructor for initialization
        protected Room(string id, string name, int capacity, List<string> equipment)
        {
            Id = id;
            Name = name;
            Capacity = capacity;
            AvailableEquipment = equipment ?? new List<string>();
        }

        //Parameterless constructor for Json deserialisation
        protected Room() { }

        public virtual bool IsSuitable(TeachingSession session)
        {
            if(Capacity < session.StudentCount)
            {
                return false;
            }

            foreach (string item in session.RequiredEquipment)
            {
                if (!AvailableEquipment.Contains(item))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
