using ScientificCalculator.App.Core;
using ScientificCalculator.App.Operations;
using ScientificCalculator.App.Utils;

namespace ScientificCalculator.App;

class Program
{
    static void Main()
    {
        Console.WriteLine("Welcome to Scientific Calculator!");

        string calculationType = InputValidator.ReadCalculationType();
        var calculator = new Calculator();

        if (calculationType == "1")
        {
            double firstNumber = InputValidator.ReadDouble("Enter first number: ");
            double secondNumber = InputValidator.ReadDouble("Enter second number: ");
            string operation = InputValidator.ReadOperation("Choose operation (+, -, *, /): ");

            double result = operation switch
            {
                "+" => calculator.Add(firstNumber, secondNumber),
                "-" => calculator.Subtract(firstNumber, secondNumber),
                "*" => calculator.Multiply(firstNumber, secondNumber),
                "/" => calculator.Divide(firstNumber, secondNumber),
                _ => throw new InvalidOperationException("Invalid operation selected.")
            };

            Console.WriteLine($"Result: {result}");
        }
        else
        {
            //scientific operations
            Console.WriteLine("\nScientific Operations:");
            Console.WriteLine("1 - Power (x^y)");
            Console.WriteLine("2 - Square Root (√x)");
            Console.WriteLine("3 - Log base 10");

            Console.Write("Choose operation (1, 2, or 3): ");
            string sciChoice = Console.ReadLine() ?? "";

            try
            {
                double result = sciChoice switch
                {
                    "1" => ScientificOperations.Power(
                        InputValidator.ReadDouble("Enter base value: "),
                        InputValidator.ReadDouble("Enter exponent value: ")
                    ),
                    "2" => ScientificOperations.SquareRoot(
                        InputValidator.ReadDouble("Enter value: ")
                    ),
                    "3" => ScientificOperations.Log(
                        InputValidator.ReadDouble("Enter value: ")
                    ),
                    _ => throw new InvalidOperationException("Invalid scientific operation")
                };
                Console.WriteLine($"Result: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}


