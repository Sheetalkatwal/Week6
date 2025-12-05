namespace Task_2
{

    using System;

    namespace Task_2
    {
        // Part 1 Delegate
        public delegate int Calculate(int a, int b);

        // Part 2 Delegate
        public delegate double DiscountStrategy(double price);

        internal class Program
        {
            // PART 1 METHODS 
            public static int Add(int a, int b)
            {
                return a + b;
            }

            public static int Subtract(int a, int b)
            {
                return a - b;
            }

            //  PART 2 METHODS
            public static double FestivalDiscount(double price)
            {
                return price * 0.80; // 20% OFF
            }

            public static double SeasonalDiscount(double price)
            {
                return price * 0.90; // 10% OFF
            }

            public static double NoDiscount(double price)
            {
                return price;
            }

            static void Main(string[] args)
            {
                //  PART 1 OUTPUT 
                Calculate calcAdd = new Calculate(Add);
                Console.WriteLine("Addition: " + calcAdd(10, 5));

                Calculate calcSub = new Calculate(Subtract);
                Console.WriteLine("Subtraction: " + calcSub(10, 5));

                //  PART 2 OUTPUT 
                double price = 1000;

                DiscountStrategy festival = new DiscountStrategy(FestivalDiscount);
                Console.WriteLine("Festival Discount Price: " + festival(price));

                DiscountStrategy seasonal = new DiscountStrategy(SeasonalDiscount);
                Console.WriteLine("Seasonal Discount Price: " + seasonal(price));

                DiscountStrategy noDisc = new DiscountStrategy(NoDiscount);
                Console.WriteLine("No Discount Price: " + noDisc(price));
            }
        }
    }
}