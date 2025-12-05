namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rectangle r = new Rectangle();

            r.Length = 5;
            r.Breadth = 3;

            Console.WriteLine("Area: " + r.GetArea());
            Console.WriteLine("Perimeter: " + r.GetPerimeter());
            Console.WriteLine(r.ShowDetails());

        }
    }
}