using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices.Swift;

class Program
{
    static void Main()
    {
        bool continueCalculating = true;
        while (continueCalculating)
        {
            Console.WriteLine("Welcome to the Calculator App!");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtraction");
            Console.WriteLine("3. Multiplication");
            Console.WriteLine("4. Division");
            Console.WriteLine("5. Exit");

            Console.Write("Enter your choice (1-5): ");
            int choice = Convert.ToInt32(Console.ReadLine());
            
            if(choice == 5)
                {
                continueCalculating = false;
                Console.WriteLine("Thank you for using the Calculator App. Goodbye!");
                break;
            }

            Console.WriteLine("Enter the first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter the second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double result = 0;

            switch(choice){
                case 1:
                    result = Add(num1, num2);
                    break;

                case 2:
                    result = Subtract(num1, num2);
                    break;

                case 3:
                    result = Multiply(num1, num2);
                    break;

                case 4:
                    if(num2 != 0)
                    {
                        result = Divide(num1, num2);
                    }
                    else
                    {
                        Console.WriteLine("Error: Division by zero is not allowed.");
                        break;
                    }
                    break;

                  default:
                    Console.WriteLine("Invalid choice. Please select a valid option.");
                    break;

            }

            Console.WriteLine($"The result is: {result}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }

    static double Add(double a, double b)
    {
        return a + b;
    }

    static double Subtract(double a, double b)
    {
        return a - b;
    }

    static double Multiply(double a, double b)
    {
        return a * b;
    }

    static double Divide(double a, double b)
    {
        return a / b;
    }
}