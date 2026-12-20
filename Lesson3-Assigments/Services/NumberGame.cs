namespace Lesson3_Assigments.Services;

public class NumberGame
{
    int correctNumber = 299;

    public void Play()
    {
        int userInput;

        do
        {
            userInput = Convert.ToInt32(Console.ReadLine());

            if (userInput > correctNumber)
            {
                Console.WriteLine("to high!");
            }
            else if (userInput < correctNumber)
            {
                Console.WriteLine("to low!");
            }
        } while (userInput != correctNumber);

        Console.WriteLine("You won!");
    }


    public void ArrayElementsTask()
    {
        int[] numbers = { 10, 25, 30, 45, 50, 65, 70 };

        int sum = 0;
        int biggestSum = numbers.Max();
        int min = numbers.Min();
        int evenCount = 0;
        foreach (var number in numbers)
        {
            sum += number;
            if (number % 2 == 0)
            {
                evenCount++;
            }
        }
        
        Console.WriteLine("sum of nubers " + sum);
        Console.WriteLine("biggest number " + biggestSum);
        Console.WriteLine("min number " + min);
        Console.WriteLine("Even numbers count: " + evenCount);
    }
    
    
    
}