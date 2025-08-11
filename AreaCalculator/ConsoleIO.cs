using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AreaCalculator
{
    public class ConsoleIO
    {
        public void DisplayMenu()
        {
            Console.WriteLine("Area Calculator");
            Console.WriteLine("===============");
            Console.WriteLine("1. Rectangle");
            Console.WriteLine("2. Triangle");
            Console.WriteLine("3. Circle");
            Console.WriteLine("4. Quit");
        }

        public int GetMenuChoice()
        {
            int choice;

            Console.Write("\nEnter choice: ");
            int.TryParse(Console.ReadLine(), out choice);

            Console.WriteLine("");

            switch (choice)
            {
                case 1:
                case 2:
                case 3:
                case 4:
                    return choice;
                default:
                    return 0;
            }
        }
        
        public double GetPositiveValue(string shape, double width, double height)
        {
            switch (shape)
            {
                case "Triangle":
                    Triangle triangle = new();
                    return triangle.GetArea(width, height);
                case "Rectangle":
                    Rectangle rectangle = new();
                    return rectangle.GetArea(width, height);
                default:
                    return 0;
            }
        }
        public double GetPositiveValue(string shape, double radius)
        {
            switch (shape)
            {
                case "Circle":
                    Circle circle = new();
                    return circle.GetArea(radius);
                default:
                    return 0;
            }
        }
    }
}