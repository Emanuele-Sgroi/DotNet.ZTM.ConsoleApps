namespace ConsoleCalculator;

class Program
{
    static void Main(string[] args)
    {
        bool exit = false;

        while (!exit)
        {
            string? userInput;

            string modeMenu =
                "Select a calculator mode:\n" +
                "1 - Basic Calculator (+  -  *  /)\n" +
                "2 - Modulo Calculator (%)\n" +
                "3 - Power Calculator (x^y)";

            Console.Clear();

            Console.WriteLine("Console-Based Calculator");
            Console.WriteLine("Type \"esc\" at any time to exit the program.\n");

            Console.WriteLine(modeMenu);
            Console.Write("Your choice: ");
            userInput = Console.ReadLine();

            switch (userInput)
            {
                case "1":
                    BasicCalculator();
                    break;
                case "2":
                    ModuleCalculator();
                    break;
                case "3":
                    PowerCalculator();
                    break;
                case "esc":
                    break;
                default:
                    Console.WriteLine("\nInvalid option. Please select a valid mode.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    break;
            }

            if (userInput == "esc")
                exit = true;
        }
    }

    static void BasicCalculator()
    {
        Console.Clear();
        Console.WriteLine("Basic Calculator mode selected\n");
        Console.WriteLine("Type \"back\" to return to the main menu or \"esc\" to exit.\n");

        string? basicNum1, basicNum2, opr;
        double? result;

        while (true)
        {
            Console.Write("Enter the first number: ");
            basicNum1 = Console.ReadLine();
            if (basicNum1 == "back") break;
            if (basicNum1 == "esc") Environment.Exit(0);

            Console.Write("Enter the second number: ");
            basicNum2 = Console.ReadLine();
            if (basicNum2 == "back") break;
            if (basicNum2 == "esc") Environment.Exit(0);

            Console.Write("Enter an operator (+  -  *  /): ");
            opr = Console.ReadLine();
            if (opr == "back") break;
            if (opr == "esc") Environment.Exit(0);

            try
            {
                switch (opr)
                {
                    case "+":
                        result = double.Parse(basicNum1) + double.Parse(basicNum2);
                        Console.WriteLine($"Result: {result}");
                        break;
                    case "-":
                        result = double.Parse(basicNum1) - double.Parse(basicNum2);
                        Console.WriteLine($"Result: {result}");
                        break;
                    case "*":
                        result = double.Parse(basicNum1) * double.Parse(basicNum2);
                        Console.WriteLine($"Result: {result}");
                        break;
                    case "/":
                        result = double.Parse(basicNum1) / double.Parse(basicNum2);
                        Console.WriteLine($"Result: {result}");
                        break;
                    default:
                        Console.WriteLine("Invalid operator. Please try again.");
                        continue;
                }

                Console.WriteLine("Ready for the next calculation...\n");
            }
            catch
            {
                Console.WriteLine("Invalid input detected. Please try again.\n");
            }
        }
    }

    static void ModuleCalculator()
    {
        Console.Clear();
        Console.WriteLine("Modulo Calculator mode selected");
        Console.WriteLine("This calculator returns the remainder of a division.\n");
        Console.WriteLine("Type \"back\" to return to the main menu or \"esc\" to exit.\n");

        string? moduleNum1, moduleNum2;
        double? result;

        while (true)
        {
            Console.Write("Enter the first number: ");
            moduleNum1 = Console.ReadLine();
            if (moduleNum1 == "back") break;
            if (moduleNum1 == "esc") Environment.Exit(0);

            Console.Write("Enter the second number: ");
            moduleNum2 = Console.ReadLine();
            if (moduleNum2 == "back") break;
            if (moduleNum2 == "esc") Environment.Exit(0);

            try
            {
                result = double.Parse(moduleNum1) % double.Parse(moduleNum2);
                Console.WriteLine($"Result: {result}");
                Console.WriteLine("Ready for the next calculation...\n");
            }
            catch
            {
                Console.WriteLine("Invalid input detected. Please try again.\n");
            }
        }
    }

    static void PowerCalculator()
    {
        Console.Clear();
        Console.WriteLine("Power Calculator mode selected\n");
        Console.WriteLine("Type \"back\" to return to the main menu or \"esc\" to exit.\n");

        string? powerNum1, powerNum2;
        double? result;

        while (true)
        {
            Console.Write("Enter the base number: ");
            powerNum1 = Console.ReadLine();
            if (powerNum1 == "back") break;
            if (powerNum1 == "esc") Environment.Exit(0);

            Console.Write("Enter the exponent: ");
            powerNum2 = Console.ReadLine();
            if (powerNum2 == "back") break;
            if (powerNum2 == "esc") Environment.Exit(0);

            try
            {
                result = Math.Pow(double.Parse(powerNum1), double.Parse(powerNum2));
                Console.WriteLine($"Result: {result}");
                Console.WriteLine("Ready for the next calculation...\n");
            }
            catch
            {
                Console.WriteLine("Invalid input detected. Please try again.\n");
            }
        }
    }
}
