// See https://aka.ms/new-console-template for more information
using System;
using Serilog;

class Program
{
    static void Main(string[] args)
    {
        
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .WriteTo.File("logs/calculator.log", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        try
        {
            Log.Information("Calculator started.");

            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Log.Information("First number entered: {Num1}", num1);

            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            Log.Information("Second number entered: {Num2}", num2);

            Console.Write("Enter operator (+, -, *, /): ");
            string op = Console.ReadLine();
            Log.Information("Operator entered: {Operator}", op);

            double result = 0;

            switch (op)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    if (num2 == 0)
                        throw new DivideByZeroException("Cannot divide by zero.");
                    result = num1 / num2;
                    break;
                default:
                    throw new InvalidOperationException("Invalid operator.");
            }

            Console.WriteLine($"Result: {result}");
            Log.Information("Calculation successful. Result: {Result}", result);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "An error occurred during calculation.");
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            Log.Information("Calculator session ended.");
            Log.CloseAndFlush();
        }
    }
}

