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

}
