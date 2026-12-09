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

        public virtual string GetHeader()
        {
            return "This should not appear";
        }

        public string RoomType => GetHeader();
    }

    public class StandardRoom : Room
    {
        public StandardRoom(string id, string name, int capacity, List<string> availableEquipment)
        : base(id, name, capacity, availableEquipment)
        { 
        }
        public StandardRoom() { }
        public override string GetHeader()
        {
            return "StandardRoom";
        }
    }

    public class ComputerLab : Room
    {
        public int WorkstationCount { get; set; }

        public ComputerLab(string id, string name, int capacity, List<string> availableEquipment, int workstationCount)
            : base(id, name, capacity, availableEquipment)
        {
            WorkstationCount = workstationCount;
        }
        public ComputerLab() { }// json constructor

        public override bool IsSuitable(TeachingSession session)
        {
            if(!base.IsSuitable(session)) return false;

            return WorkstationCount >= session.StudentCount;
        }
        public override string GetHeader()
        {
            return "ComputerLab";
        }
    }

    public class LectureTheatre : Room
    {
        public bool HasMicrophoneSystem { get; set; }

        public LectureTheatre(string id, string name, int capacity, List<string> availableEquipment, bool hasMicSystem)
            : base(id, name, capacity, availableEquipment)
        {
            HasMicrophoneSystem = hasMicSystem;
        }

        public LectureTheatre() { }

        public override bool IsSuitable(TeachingSession session)
        {
            if (!base.IsSuitable(session)) return false;

            if(session.StudentCount >= 50 && !HasMicrophoneSystem)
                return false;

            return true;
        }

        public override string GetHeader()
        {
            return "LectureTheatre";
        }
    }
}
