namespace Task_2._1
{
    using System;

    namespace Task_2
    {
        // Delegate for discount calculation
        public delegate double DiscountStrategy(double price);

        internal class Program
        {
            //  DISCOUNT METHODS 
            public static double FestivalDiscount(double price)
            {
                return price * 0.80;   // 20% OFF
            }

            public static double SeasonalDiscount(double price)
            {
                return price * 0.90;   // 10% OFF
            }

            public static double NoDiscount(double price)
            {
                return price;   // No discount applied
            }

            //  TASK 2.1 
            public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
            {
                return strategy(originalPrice);
            }

            //  MAIN METHOD 
            static void Main(string[] args)
            {
                double originalPrice = 1000;

                Console.WriteLine("\n----- Using Discount Methods -----");

                //  TASK 2.2 
                Console.WriteLine("Festival Discount: " +
                    CalculateFinalPrice(originalPrice, FestivalDiscount));

                Console.WriteLine("Seasonal Discount: " +
                    CalculateFinalPrice(originalPrice, SeasonalDiscount));

                Console.WriteLine("No Discount: " +
                    CalculateFinalPrice(originalPrice, NoDiscount));


                Console.WriteLine("\n----- Using Lambda Expression -----");

                // TASK 2.3 
                // 30% discount using Lambda
                double finalPriceLambda = CalculateFinalPrice(originalPrice, price => price * 0.70);

                Console.WriteLine("30% Lambda Discount: " + finalPriceLambda);
            }
        }
    }
}