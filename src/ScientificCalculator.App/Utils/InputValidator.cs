namespace ScientificCalculator.App.Utils;

public static class InputValidator
{
    public static double ReadDouble(string message)
    {
        double value;

        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? "";

            if (double.TryParse(input, out value))
            {
                return value;
            }

            Console.WriteLine("Invalid input. Please enter a valid number.");
        }
    }

    public static string ReadOperation(string message)
    {
        while (true)
        {
            Console.Write(message);
            string operation = Console.ReadLine() ?? "";

            if (operation == "+" || operation == "-" || operation == "*" || operation == "/")
            {
                return operation;
            }

            Console.WriteLine("Invalid operation. Choose +, -, *, or /.");
        }
    }

    public static string ReadCalculationType()
    {
        while (true)
        {
            Console.WriteLine("\nChoose calculation type:");
            Console.WriteLine("1 - Basic (+, -, *, /)");
            Console.WriteLine("2 - Scientific (power, sqrt, log)");
            Console.Write("Enter choice (1 or 2): ");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1" || choice == "2")
                return choice;

            Console.WriteLine("Invalid choice. Please enter 1 or 2.");
        }
    }

}
