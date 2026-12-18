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
}