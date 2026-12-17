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

}
