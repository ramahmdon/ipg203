using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    // صنف يمثل جناح الفندق
    public class Suite : RoomBase, IRoomServiceable
    {
        // هل الغرفة محجوزة
        private bool _isBooked;
        // سعر الليلة
        private decimal _pricePerNight;

        // بناء الجناح مع المعلومات
        public Suite(string name, decimal pricePerNight, int floorNumber, int capacity, bool hasAirConditioning)
            : base(name, floorNumber, capacity, hasAirConditioning)
        {
            Validator.ValidatePrice(pricePerNight);
            _pricePerNight = pricePerNight;
        }

        // خاصية سعر الليلة
        public decimal PricePerNight
        {
            get => _pricePerNight;
            private set
            {
                Validator.ValidatePrice(value);
                _pricePerNight = value;
            }
        }

        // خاصية هل الغرفة محجوزة
        public bool IsBooked => _isBooked;

        // دالة لحجز الجناح
        public override void Book()
        {
            if (_isBooked) return;
            _isBooked = true;
            Status = RoomStatus.Booked;
            BookingCounter.TotalBookings++;
        }

        // دالة لإلغاء الحجز
        public override void Cancel()
        {
            if (!_isBooked) return;
            _isBooked = false;
            Status = RoomStatus.Available;
            BookingCounter.TotalBookings--;
        }

        // دالة تعرض معلومات الجناح
        public override string GetInfo()
        {
            return base.GetInfo() + $" - Suite - Price: {PricePerNight:C} - Booked: {IsBooked}";
        }

        // طلب خدمة للجناح
        public void RequestService(RoomServiceType serviceType)
        {
            Console.WriteLine($"Service requested: {serviceType} for Suite {Name}");
        }
    }
    // صنف يمثل غرفة مفردة
    public class SingleRoom : RoomBase
    {
        private bool _isBooked;
        private decimal _pricePerNight;

        public SingleRoom(string name, decimal pricePerNight, int floorNumber, int capacity, bool hasAirConditioning)
            : base(name, floorNumber, capacity, hasAirConditioning)
        {
            Validator.ValidatePrice(pricePerNight);
            _pricePerNight = pricePerNight;
        }

        public decimal PricePerNight
        {
            get => _pricePerNight;
            private set
            {
                Validator.ValidatePrice(value);
                _pricePerNight = value;
            }
        }

        public bool IsBooked => _isBooked;

        public override void Book()
        {
            if (_isBooked) return;
            _isBooked = true;
            Status = RoomStatus.Booked;
            BookingCounter.TotalBookings++;
        }

        public override void Cancel()
        {
            if (!_isBooked) return;
            _isBooked = false;
            Status = RoomStatus.Available;
            BookingCounter.TotalBookings--;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" - Single - Price: {PricePerNight:C} - Booked: {IsBooked}";
        }
    }
    // صنف يمثل غرفة مزدوجة
    public class DoubleRoom : RoomBase, IRoomServiceable
    {
        private bool _isBooked;
        private decimal _pricePerNight;

        public DoubleRoom(string name, decimal pricePerNight, int floorNumber, int capacity, bool hasAirConditioning)
            : base(name, floorNumber, capacity, hasAirConditioning)
        {
            Validator.ValidatePrice(pricePerNight);
            _pricePerNight = pricePerNight;
        }

        public decimal PricePerNight
        {
            get => _pricePerNight;
            private set
            {
                Validator.ValidatePrice(value);
                _pricePerNight = value;
            }
        }

        public bool IsBooked => _isBooked;

        public override void Book()
        {
            if (_isBooked) return;
            _isBooked = true;
            Status = RoomStatus.Booked;
            BookingCounter.TotalBookings++;
        }

        public override void Cancel()
        {
            if (!_isBooked) return;
            _isBooked = false;
            Status = RoomStatus.Available;
            BookingCounter.TotalBookings--;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" - Double - Price: {PricePerNight:C} - Booked: {IsBooked}";
        }

        // طلب خدمة للغرفة
        public void RequestService(RoomServiceType serviceType)
        {
            Console.WriteLine($"Service requested: {serviceType} for DoubleRoom {Name}");
        }
    }

}
