namespace Task_6_qn_1
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    namespace Task_6
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                //  TOUR BOOKINGS LIST 
                List<TourBooking> bookings = new List<TourBooking>
            {
                new TourBooking { CustomerName = "Sital", Destination = "Biratchowk", Price = 9000, DurationInDay = 3, IsInternational = false },
                new TourBooking { CustomerName = "Sandhya", Destination = "Pokhara", Price = 4500, DurationInDay = 5, IsInternational = true },
                new TourBooking { CustomerName = "Anshu", Destination = "Salakpur", Price = 6000, DurationInDay = 4, IsInternational = false },
                new TourBooking { CustomerName = "Sarina", Destination = "Kathmandu", Price = 12000, DurationInDay = 6, IsInternational = true },
                new TourBooking { CustomerName = "Nispal", Destination = "Itahari", Price = 8500, DurationInDay = 2, IsInternational = false }
            };

                //  FILTER 1: Tours above Rs. 10,000 
                var expensiveTours = bookings.Where(t => t.Price > 10000);

                Console.WriteLine("----- Tours Above Rs. 10,000 -----");
                foreach (var tour in expensiveTours)
                {
                    Console.WriteLine($"{tour.CustomerName} → {tour.Destination} → Rs. {tour.Price}");
                }

                // ------------------ FILTER 2: Tours more than 4 days ------------------
                var longTours = bookings.Where(t => t.DurationInDay > 4);

                Console.WriteLine("\n----- Tours Lasting More Than 4 Days -----");
                foreach (var tour in longTours)
                {
                    Console.WriteLine($"{tour.CustomerName} → {tour.Destination} → {tour.DurationInDay} days");
                }
            }
        }

        //  SUPPORTING CLASS 
        class TourBooking
        {
            public string CustomerName { get; set; }
            public string Destination { get; set; }
            public double Price { get; set; }
            public int DurationInDay { get; set; }
            public bool IsInternational { get; set; }
        }
    }
}