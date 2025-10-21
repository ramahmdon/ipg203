using ClassLibrary1;
using System;
using System.Linq;
namespace ticF24HotelBooking
{
    // Main program class
    internal class Program
    {
        // Create manager to handle rooms
        static Manager manager = new Manager();
        static void Main(string[] args)
        {
            // Subscribe to event when all rooms are booked
            manager.AllRoomsBooked += (message, total) =>
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n{message}");
                Console.WriteLine($"Total bookings: {total}\n");
                Console.ResetColor();
            };

            // Add some rooms to start with
            manager.Add(new SingleRoom("Single 101", 50m, 1, 1, true));
            manager.Add(new DoubleRoom("Double 201", 80m, 2, 2, true));
            manager.Add(new Suite("Suite 301", 150m, 3, 4, true));

            // Main menu loop
            while (true)
            {
                Console.WriteLine("\n==== Hotel Booking System ====");
                Console.WriteLine("1. Show all rooms");
                Console.WriteLine("2. Book a room");
                Console.WriteLine("3. Book all available rooms");
                Console.WriteLine("4. Cancel a booking");
                Console.WriteLine("5. Request room service");
                Console.WriteLine("6. Add a new room");
                Console.WriteLine("7. Show booking counter");
                Console.WriteLine("0. Exit");
                Console.Write("Select an option: ");
                var input = Console.ReadLine();
                Console.WriteLine();
                switch (input)
                {
                    case "1":
                        ShowAllRooms(); // Show all rooms
                        break;
                    case "2":
                        BookRoom(); // Book a specific room
                        break;
                    case "3":
                        BookAllRooms(); // Book all rooms
                        break;
                    case "4":
                        CancelBooking(); // Cancel a booking
                        break;
                    case "5":
                        RequestService(); // Request service for a room
                        break;
                    case "6":
                        AddRoom(); // Add a new room
                        break;
                    case "7":
                        Console.WriteLine($"Total bookings: {BookingCounter.TotalBookings}"); // Show booking counter
                        break;
                    case "0":
                        Console.WriteLine("Goodbye!"); // Exit program
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        // Show all rooms in the system
        static void ShowAllRooms()
        {
            Console.WriteLine("--- Room List ---");
            int idx = 1;
            foreach (var room in manager.Items)
            {
                Console.WriteLine($"{idx}. {room.GetInfo()}");
                idx++;
            }
            if (manager.Items.Count == 0)
                Console.WriteLine("No rooms available.");
        }

        // Book a specific room by number
        static void BookRoom()
        {
            ShowAllRooms();
            Console.Write("Enter room number to book: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num > 0 && num <= manager.Items.Count)
            {
                var room = manager.Items[num - 1];
                try
                {
                    room.Book();
                    Console.WriteLine("Room booked successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Booking error: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Invalid room number.");
            }
        }

        // Book all available rooms
        static void BookAllRooms()
        {
            try
            {
                manager.BookAllAvailable();
                Console.WriteLine("All available rooms booked.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Booking error: {ex.Message}");
            }
        }

        // Cancel a booking for a room
        static void CancelBooking()
        {
            ShowAllRooms();
            Console.Write("Enter room number to cancel booking: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num > 0 && num <= manager.Items.Count)
            {
                var room = manager.Items[num - 1];
                try
                {
                    room.Cancel();
                    Console.WriteLine("Booking cancelled successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Cancel error: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Invalid room number.");
            }
        }

        // Request a service for a room
        static void RequestService()
        {
            ShowAllRooms();
            Console.Write("Enter room number to request service: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num > 0 && num <= manager.Items.Count)
            {
                var room = manager.Items[num - 1];
                if (room is IRoomServiceable serviceableRoom)
                {
                    Console.WriteLine("Select service type:");
                    foreach (var val in Enum.GetValues(typeof(RoomServiceType)))
                    {
                        Console.WriteLine($"{(int)val}. {val}");
                    }
                    Console.Write("Service number: ");
                    if (int.TryParse(Console.ReadLine(), out int serviceNum) && Enum.IsDefined(typeof(RoomServiceType), serviceNum))
                    {
                        var serviceType = (RoomServiceType)serviceNum;
                        serviceableRoom.RequestService(serviceType);
                        Console.WriteLine("Service requested successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid service type.");
                    }
                }
                else
                {
                    Console.WriteLine("This room does not support services.");
                }
            }
            else
            {
                Console.WriteLine("Invalid room number.");
            }
        }

        // Add a new room to the system
        static void AddRoom()
        {
            Console.WriteLine("Select room type:");
            Console.WriteLine("1. Single Room");
            Console.WriteLine("2. Double Room");
            Console.WriteLine("3. Suite");
            Console.Write("Type number: ");
            var typeInput = Console.ReadLine();
            Console.Write("Enter room name: ");
            var name = Console.ReadLine();
            Console.Write("Enter price per night: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                Console.WriteLine("Invalid price.");
                return;
            }
            Console.Write("Enter floor number: ");
            if (!int.TryParse(Console.ReadLine(), out int floor))
            {
                Console.WriteLine("Invalid floor number.");
                return;
            }
            Console.Write("Enter capacity (number of people): ");
            if (!int.TryParse(Console.ReadLine(), out int capacity))
            {
                Console.WriteLine("Invalid capacity.");
                return;
            }
            Console.Write("Has air conditioning? (y/n): ");
            var acInput = Console.ReadLine();
            bool hasAC = acInput?.Trim().ToLower() == "y";

            try
            {
                RoomBase room = null;
                switch (typeInput)
                {
                    case "1":
                        room = new SingleRoom(name, price, floor, capacity, hasAC);
                        break;
                    case "2":
                        room = new DoubleRoom(name, price, floor, capacity, hasAC);
                        break;
                    case "3":
                        room = new Suite(name, price, floor, capacity, hasAC);
                        break;
                    default:
                        Console.WriteLine("Invalid room type.");
                        return;
                }
                manager.Add(room);
                Console.WriteLine("Room added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding room: {ex.Message}");
            }
        }
    }
}
