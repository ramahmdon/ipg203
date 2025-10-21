using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    // أنواع الخدمات المتاحة للغرف
    public enum RoomServiceType
    {
        Cleaning,
        Breakfast,
        Internet,
        Laundry
    }

    // صنف مجرد يمثل خدمة للغرفة
    public abstract class RoomService
    {
        public RoomServiceType ServiceType { get; }
        public DateTime RequestedAt { get; }

        protected RoomService(RoomServiceType type)
        {
            ServiceType = type;
            RequestedAt = DateTime.Now;
        }

        public abstract string GetServiceInfo();
    }
    // صنف يمثل الفندق
    public class Hotel
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public List<RoomBase> Rooms { get; } = new List<RoomBase>();

        public Hotel(string name, string address)
        {
            Name = name;
            Address = address;
        }

        // إضافة غرفة للفندق
        public void AddRoom(RoomBase room)
        {
            if (room == null) throw new ArgumentNullException(nameof(room));
            Rooms.Add(room);
        }

        // جلب الغرف حسب الحالة
        public IEnumerable<RoomBase> GetRoomsByStatus(RoomStatus status)
        {
            return Rooms.Where(r => r.Status == status);
        }

        // جلب الغرف حسب النوع
        public IEnumerable<RoomBase> GetRoomsByType<T>() where T : RoomBase
        {
            return Rooms.OfType<T>();
        }
    }

    // حالة الغرفة
    public enum RoomStatus
    {
        Available,
        Booked,
        Maintenance
    }
    // مدير الغرف في النظام
    public class Manager
    {
        private readonly List<RoomBase> _items = new List<RoomBase>();

        public IReadOnlyList<RoomBase> Items => _items.AsReadOnly();

        public event BookingStatusHandler AllRoomsBooked;

        // إضافة غرفة للنظام
        public void Add(RoomBase item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            _items.Add(item);
        }

        // حجز جميع الغرف المتاحة
        public void BookAllAvailable()
        {
            foreach (var room in _items)
            {
                room.Book();
            }

            bool allBooked = true;
            foreach (var r in _items)
            {
                var prop = r.GetType().GetProperty("IsBooked");
                if (prop == null || !(bool)prop.GetValue(r))
                {
                    allBooked = false;
                    break;
                }
            }

            if (allBooked)
            {
                AllRoomsBooked?.Invoke("All rooms have been booked.", BookingCounter.TotalBookings);
            }
        }

        // طباعة جميع الغرف
        public void PrintAll()
        {
            foreach (var item in _items)
            {
                Console.WriteLine(item.GetInfo());
            }
        }
    }
}
