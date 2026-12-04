using System;

namespace Lab3Uml
{
    internal class Car
    {
        public string Brand { get; set; }      // text
        public string Model { get; set; }      // text
        public int Year { get; set; }          // whole number
        public double Price { get; set; }      // decimal number
        public bool IsElectric { get; set; }   // true / false
        public Car(string brand, string model, int year, double price, bool isElectric)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Price = price;
            IsElectric = isElectric;
        }


        public void DisplayInfo()
        {
            Console.WriteLine("Car: " + Brand + " " + Model);
            Console.WriteLine("Year: " + Year);
            Console.WriteLine("Price: $" + Price);
            Console.WriteLine("Electric: " + (IsElectric ? "Yes" : "No"));
        }
        public int GetAge(int currentYear)
        {
            return currentYear - Year;
        }
        public double ApplyDiscount(double percent)
        {
            double discount = Price * percent / 100;
            return Price - discount;
        }
    }
}
