// Anais BEZIER 


using System;

namespace Lab3Uml
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Lab 3: Car Class =====");
            Console.WriteLine();

            Car car1 = new Car("Toyota", "Corolla", 2018, 18500.00, false);
            Car car2 = new Car("Tesla", "Model 3", 2023, 45000.00, true);

            car1.DisplayInfo();
            Console.WriteLine("Age: " + car1.GetAge(2026) + " years");
            Console.WriteLine("Price after 10% discount: $" + car1.ApplyDiscount(10));
            Console.WriteLine();

            car2.DisplayInfo();
            Console.WriteLine("Age: " + car2.GetAge(2026) + " years");
            Console.WriteLine("Price after 5% discount: $" + car2.ApplyDiscount(5));
            Console.WriteLine();
            car1.Price = 17000.00;
            Console.WriteLine("New price of the " + car1.Brand + ": $" + car1.Price);
        }
    }
}
