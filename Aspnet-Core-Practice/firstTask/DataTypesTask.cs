namespace Aspnet_Core_Practice.firstTask;

public class DataTypesTask
{

    public void CrunchTwoNumbers()
    {
        Console.WriteLine("enter first number ");
        decimal firstNumber = Convert.ToDecimal(Console.ReadLine());
        
        Console.WriteLine("enter second number ");
        decimal secondNumber = Convert.ToDecimal(Console.ReadLine());
        
        decimal sum = firstNumber + secondNumber;
        Console.WriteLine("The sum is: " + sum);
        
        decimal subtraction = firstNumber - secondNumber;    
        Console.WriteLine("The subtraction is: " + subtraction);
        
        decimal multiplication = firstNumber * secondNumber;
        Console.WriteLine("The multiplication is: " + multiplication);
        
        
        if (firstNumber == 0 || secondNumber == 0)
        {
            Console.WriteLine("division by zero is not allowed.");
        }
        else
        {
            decimal division = firstNumber / secondNumber;
            Console.WriteLine("The division is: " + division);
        }
     
    }

    public void ParityVerdict()
    {
        Console.WriteLine("enter  number ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (number % 2 == 0)
        {
            Console.WriteLine("Result: Even");
        }
        else
        {
            Console.WriteLine("Result: Odd");
        }
    }

    public void AgeGateCheck()
    {
        Console.WriteLine("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        if (age >= 18)
        {
            Console.WriteLine("You are adult");
        }
        else
        {
            Console.WriteLine("You are not adult");
        }
    }

    public void LargestNumber()
    {
        Console.WriteLine("Enter first number:");
        decimal number1 = Convert.ToDecimal(Console.ReadLine());
        
        Console.WriteLine("Enter second number:");
        decimal number2 = Convert.ToDecimal(Console.ReadLine());
        
        Console.WriteLine("Enter third number:");
        decimal number3 = Convert.ToDecimal(Console.ReadLine());
        
        if (number1 == number2 && number2 == number3)
        {
            Console.WriteLine("All three numbers are equal: " + number1);
        }
        else if (number1 > number2 && number1 > number3)
        {
            Console.WriteLine("Largest number: " + number1);
        }
        else if (number2 > number1 && number2 > number3)
        {
            Console.WriteLine("Largest number: " + number2);
        }
        else if (number3 > number1 && number3 > number2)
        {
            Console.WriteLine("Largest number: " + number3);
        }
        else if (number1 == number2)
        {
            Console.WriteLine("Two numbers share the largest value: " + number1);
        }
        else if (number1 == number3)
        {
            Console.WriteLine("Two numbers share the largest value: " + number1);
        }
        else
        {
            Console.WriteLine("Two numbers share the largest value: " + number2);
        }
    }

    public void StudentGrade()
    {
        Console.WriteLine("Enter student's score:");
        int score = Convert.ToInt32(Console.ReadLine());

        if (score < 0 || score > 100)
        {
            Console.WriteLine("Invalid score");
        }
        else if (score >= 90)
        {
            Console.WriteLine("Grade: A");
        }
        else if (score >= 80)
        {
            Console.WriteLine("Grade: B");
        }
        else if (score >= 70)
        {
            Console.WriteLine("Grade: C");
        }
        else if (score >= 50)
        {
            Console.WriteLine("Grade: D");
        }
        else
        {
            Console.WriteLine("Grade: F");
        }
    }

}
