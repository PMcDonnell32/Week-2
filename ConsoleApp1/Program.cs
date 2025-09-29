using System;

namespace CoolCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            bool keepRunning = true;

            while (keepRunning)
            {
                Console.Clear();
                Console.WriteLine("----Calc----");
                Console.Write("Enter first number: ");
                double num1 = GetValidNumber();

                Console.Write("Enter an operator (+, -, *, /): ");
                string op = GetValidOperator();

                Console.Write("Enter second number: ");
                double num2 = GetValidNumber();

                double result = Calculate(num1, num2, op);

                Console.WriteLine($"\nResult: {num1} {op} {num2} = {result}");

                Console.Write("\nDo you want to perform another calculation? (y/n): ");
                string choice = Console.ReadLine().ToLower();

                keepRunning = (choice == "y");
            }

            Console.WriteLine("\nAll the Breasts!");
        }

        static double GetValidNumber()
        {
            while (true)
            {
                if (double.TryParse(Console.ReadLine(), out double number))
                    return number;
                Console.Write("Invalid input. Please enter a valid number: ");
            }
        }

        static string GetValidOperator()
        {
            while (true)
            {
                string op = Console.ReadLine();
                if (op == "+" || op == "-" || op == "*" || op == "/")
                    return op;
                Console.Write("Invalid operator. Please enter one of (+, -, *, /): ");
            }
        }

        static double Calculate(double a, double b, string op)
        {
            switch (op)
            {
                case "+": return a + b;
                case "-": return a - b;
                case "*": return a * b;
                case "/":
                    if (b == 0)
                    {
                        Console.WriteLine("Error: Division by zero.");
                        return double.NaN;
                    }
                    return a / b;
                default:
                    return 0;
            }
        }
    }
}
