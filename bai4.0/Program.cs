// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Calculator");
            Console.WriteLine("2. Function x = y² + 2y + 1");
            Console.WriteLine("3. Speed calculation");
            Console.WriteLine("4. Surface area and volume of sphere");
            Console.WriteLine("5. Check vowel, digit or symbol");
            Console.WriteLine("0. Exit");

            Console.Write("Enter your choice: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Calculator();
                    break;

                case 2:
                    FunctionValue();
                    break;

                case 3:
                    SpeedCalculation();
                    break;

                case 4:
                    SphereCalculation();
                    break;

                case 5:
                    CharacterCheck();
                    break;

                case 0:
                    Console.WriteLine("Program ended.");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

        } while (choice != 0);
    }

    // 1. Calculator
    static void Calculator()
    {
        Console.Write("Enter first number: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Enter operator (+, -, *, /): ");
        char op = char.Parse(Console.ReadLine());

        switch (op)
        {
            case '+':
                Console.WriteLine("Result = " + (a + b));
                break;

            case '-':
                Console.WriteLine("Result = " + (a - b));
                break;

            case '*':
                Console.WriteLine("Result = " + (a * b));
                break;

            case '/':
                if (b != 0)
                    Console.WriteLine("Result = " + (a / b));
                else
                    Console.WriteLine("Cannot divide by zero!");
                break;

            default:
                Console.WriteLine("Invalid operator!");
                break;
        }
    }

    // 2. Function x = y² + 2y + 1
    static void FunctionValue()
    {
        Console.WriteLine(" y\t x");

        for (int y = -5; y <= 5; y++)
        {
            int x = y * y + 2 * y + 1;
            Console.WriteLine($"{y}\t{x}");
        }
    }

    // 3. Speed calculation
    static void SpeedCalculation()
    {
        Console.Write("Enter distance (meters): ");
        double distance = double.Parse(Console.ReadLine());

        Console.Write("Enter hours: ");
        int hours = int.Parse(Console.ReadLine());

        Console.Write("Enter minutes: ");
        int minutes = int.Parse(Console.ReadLine());

        Console.Write("Enter seconds: ");
        int seconds = int.Parse(Console.ReadLine());

        double totalTime = hours + (minutes / 60.0) + (seconds / 3600.0);

        double kmh = (distance / 1000) / totalTime;
        double mph = kmh * 0.621371;

        Console.WriteLine("Speed in km/h = " + kmh);
        Console.WriteLine("Speed in miles/h = " + mph);
    }

    // 4. Sphere calculation
    static void SphereCalculation()
    {
        Console.Write("Enter radius: ");
        double r = double.Parse(Console.ReadLine());

        double surface = 4 * Math.PI * r * r;
        double volume = (4.0 / 3.0) * Math.PI * r * r * r;

        Console.WriteLine("Surface Area = " + surface);
        Console.WriteLine("Volume = " + volume);
    }

    // 5. Character check
    static void CharacterCheck()
    {
        Console.Write("Enter a character: ");
        char ch = char.Parse(Console.ReadLine());

        if ("aeiouAEIOU".Contains(ch))
        {
            Console.WriteLine("It is a vowel.");
        }
        else if (char.IsDigit(ch))
        {
            Console.WriteLine("It is a digit.");
        }
        else
        {
            Console.WriteLine("It is another symbol.");
        }
    }
}
