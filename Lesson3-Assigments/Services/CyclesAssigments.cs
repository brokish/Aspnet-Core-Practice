namespace Lesson3_Assigments.Services;

public class CyclesAssigments
{
    public void PrintEvenNumbers()
    {
        //even
        for (int number = 0; number <= 100; number += 2)
        {
            Console.WriteLine(number + "" + "even numbers");
        }
        
        //odd
        for (int number = 0; number <= 100; number++)
        {
            if (number % 2 != 0)
            {
                Console.WriteLine(number + "" + "odd numbers");
            }
        }
        
        //reverse
        for (int number = 100; number >= 1; number--)
        {
            Console.WriteLine(number + "" + "reverse number");
        }
    }

    public void SumNumbersFromOneToN()
    {
        Console.Write("Enter N: ");
        int n = int.Parse(Console.ReadLine() ?? throw new InvalidOperationException("Input is required."));
        long sum = 0;

        for (int number = 1; number <= n; number++)
        {
            sum += number;
        }

        Console.WriteLine(sum);
    }

    public void StudentList()
    {
        string[] students = { "John", "Alice", "Bob", "Eve", "Charlie" };
        
        foreach(string student in students)
        {
            Console.WriteLine(student);
            
           
        };
        Console.WriteLine(students.Length + " სტუდენტია ლისტში");

        foreach (string student in students)
        {
            if(student.Length > 4)
            {
                Console.WriteLine(student + " 4 ზე მეტი სიმბოლოს მქონე სტუდენტი");
            }
        }


    }

    public void AuthSystem()
    {
        Console.Write("Enter password: ");
        string correctPassword = "admin123";
        
        string password = Console.ReadLine() ?? throw new InvalidOperationException("Input is required.");

        while (password != correctPassword)
        {
            Console.Write("Enter correct password: ");
            if (Console.ReadLine() == correctPassword)
            {
                Console.WriteLine("welcome to system");
                break;
            }
        }
    }

    public void ArithmeticOperator()
    {
        try
        {
            Console.Write("Enter first number: ");
            decimal firstNumber = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Enter second number: ");
            decimal secondNumber = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Choose operation (+, -, *, /): ");
            string? operation = Console.ReadLine()?.Trim();

            switch (operation)
            {
                case "+":
                    Console.WriteLine(firstNumber + secondNumber);
                    break;
                case "-":
                    Console.WriteLine(firstNumber - secondNumber);
                    break;
                case "*":
                    Console.WriteLine(firstNumber * secondNumber);
                    break;
                case "/":
                    Console.WriteLine(firstNumber / secondNumber);
                    break;
                default:
                    Console.WriteLine("Invalid operation");
                    break;
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("please enter a valid number.");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero.");
        }
    }

    public void StarTriangle()
    {
        Console.Write("Enter number of rows: ");
        int rows = int.Parse(Console.ReadLine());

        int i = 1;
        do
        {
            int j = 1;
            do
            {
                Console.Write("*");
                j++;
            } while (j <= i);
            Console.WriteLine();
            i++;
        } while (i <= rows);
    }

    public void MultiplicationTable()
    {
        Console.Write("Enter max number: ");
        int max = int.Parse(Console.ReadLine());

        int i = 1;
        do
        {
            int j = 1;
            do
            {
                Console.Write((i * j) + "\t");
                j++;
            } while (j <= max);
            Console.WriteLine();
            i++;
        } while (i <= max);
    }

}
