
public delegate void calculation_preformer(string operation, double x, double y, double result);

public class Calculator
{
    public event calculation_preformer calculation;

    public void add(double x, double y)
    {
        double result = x + y;
        event_calc("Add", x, y, result);
    }

    public void subtract(double x, double y)
    {
        double result = x - y;
        event_calc("Subtract", x, y, result);
    }

    public void multiply(double x, double y)
    {
        double result = x * y;
        event_calc("Multiply", x, y, result);
    }

    public void divide(double x, double y)
    {
        if (y == 0)
        {
            Console.WriteLine("Error: Division by zero.");
        }
        else
        {
            double result = x / y;
            event_calc("Divide", x, y, result);
        }
    }

    protected virtual void event_calc(string operation , double x, double y, double result)
    {
        if (calculation != null)
        {
            calculation(operation, x, y, result);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Calculator calculator = new Calculator();
        calculator.calculation += display_result;
        Console.WriteLine("Enter: add|sub|mul|div number1 number2 (or exit)");

        while (true)
        {
            Console.Write("> ");
            string input = Console.ReadLine();

            if (input.ToLower() == "exit")
                break;

            string[] parts = input.Split(' ');
            if (parts.Length != 3)
            {
                Console.WriteLine("Bad format. Try: add 2 3");
                continue;
            }

            string cmd = parts[0].ToLower();

            if (!double.TryParse(parts[1], out double a) ||
                !double.TryParse(parts[2], out double b))
            {
                Console.WriteLine("Please enter two valid numbers.");
                continue;
            }

            switch (cmd)
            {
                case "add":
                    calculator.add(a, b);
                    break;
                case "sub":
                    calculator.subtract(a, b);
                    break;
                case "mul":
                    calculator.multiply(a, b);
                    break;
                case "div":
                    calculator.divide(a, b);
                    break;
                default:
                    Console.WriteLine("Unknown command. Use add, sub, mul, or div.");
                    break;
            }
        }
    }

    static void display_result(string operation, double x, double y, double result)
    {
        Console.WriteLine("{0}: {1} and {2} = {3}", operation, x, y, result);
    }
}

  