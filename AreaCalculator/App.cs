using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AreaCalculator
{
    public class App
    {
        private ConsoleIO _io = new();
        private int _choice;
        private bool _killProgram;

        public void Run()
        {

            do 
            {
                _io.DisplayMenu();

                _choice = _io.GetMenuChoice();

                switch (_choice)
                {
                    case 1:
                        CalculateRectangle();
                        break;
                    case 2:
                        CalculateTriangle();
                        break;
                    case 3:
                        CalculateCircle();
                        break;
                    case 4:
                        _killProgram = true;
                        break;
                    default:
                        Console.WriteLine("Please enter a valid input");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                }
            } while (!_killProgram);   
        }
        private void CalculateRectangle()
        {
            double width, height, result;

            Console.Write("Enter Width: ");
            double.TryParse(Console.ReadLine(), out width);

            Console.Write("Enter Height: ");
            double.TryParse(Console.ReadLine(), out height);

            result = _io.GetPositiveValue("Rectangle", width, height);

            Console.WriteLine($"\nThe area of a rectangle {width} x {height} is {result}.");
            Console.WriteLine("Press any key to continue...");

            Console.ReadKey();
            Console.Clear();
        }
        private void CalculateTriangle()
        {
            double width, height, result;

            Console.Write("Enter Base Width: ");
            double.TryParse(Console.ReadLine(), out width);

            Console.Write("Enter Height: ");
            double.TryParse(Console.ReadLine(), out height);

            result = _io.GetPositiveValue("Triangle", width, height);

            Console.WriteLine($"\nThe area of a Triangle {width} x {height} is {result}.");
            Console.WriteLine("Press any key to continue...");

            Console.ReadKey();
            Console.Clear();
        }

        private void CalculateCircle()
        {
            double radius, result;

            Console.Write("Enter Base Radius: ");
            double.TryParse(Console.ReadLine(), out radius);

            result = _io.GetPositiveValue("Circle", radius);

            Console.WriteLine($"\nThe area of a Circle with a radius of {radius} is {result}.");
            Console.WriteLine("Press any key to continue...");

            Console.ReadKey();
            Console.Clear();
        }
    }
}