using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    // عداد الحجوزات في النظام
    public static class BookingCounter
    {
        private static int _totalBookings;

        public static int TotalBookings
        {
            get => _totalBookings;
            set
            {
                if (value < 0) _totalBookings = 0;
                else _totalBookings = value;
            }
        }
    }
    // صنف للتحقق من صحة البيانات
    public static class Validator
    {
        public static void ValidatePrice(decimal price)
        {
            if (price < 0) throw new ArgumentException("Price must be non-negative.");
        }

        public static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.");
        }
    }
    // مندوب لإشعار حالة الحجز
    public delegate void BookingStatusHandler(string message, int totalBookings);

}
