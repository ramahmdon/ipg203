using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    // صنف أساسي يمثل الغرفة في الفندق
    public abstract class RoomBase : IRoom
    {
        private readonly Guid _id;
        private string _name;
        public int FloorNumber { get; protected set; }
        public int Capacity { get; protected set; }
        public bool HasAirConditioning { get; protected set; }
        // حالة الغرفة (متاحة، محجوزة، صيانة)
        public RoomStatus Status { get; protected set; } = RoomStatus.Available;
        protected RoomBase(string name, int floorNumber, int capacity, bool hasAirConditioning)
        {
            _id = Guid.NewGuid();
            Name = name;
            FloorNumber = floorNumber;
            Capacity = capacity;
            HasAirConditioning = hasAirConditioning;
        }

        public Guid Id => _id;

        public string Name
        {
            get => _name;
            protected set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be empty.");
                _name = value;
            }
        }

        public abstract void Book();

        public abstract void Cancel();
        // دالة تعرض معلومات الغرفة
        public virtual string GetInfo()
        {
            return $"{GetType().Name}: {Name} (ID: {Id}) - Floor: {FloorNumber} - Capacity: {Capacity} - AC: {(HasAirConditioning ? "Yes" : "No")} - Status: {Status}";
        }
    }

}
