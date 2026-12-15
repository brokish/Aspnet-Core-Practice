namespace Aspnet_Core_Practice.firstTask;

public class DataTypesAndLogicalOperatorsTasks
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

    public void DiscountSystem()
    {
        Console.WriteLine("Enter Product Price");
        decimal price = Convert.ToDecimal(Console.ReadLine());
        
        Console.WriteLine("Are you VIP Costumer? type yes or no");
        bool answer = string.Equals(Console.ReadLine(), "yes", StringComparison.OrdinalIgnoreCase);

        decimal discount = 0;

        if (answer)
        {
            discount = 20;
        }
        else if (!answer && price > 100)
        {
            discount = 10;
        }
        else
        {
            discount = 0;
        }

        decimal finalPrice = price - (price * discount / 100);

        Console.WriteLine("Discount: " + discount + "%");
        Console.WriteLine("Final price: " + finalPrice + " GEL");
    }

    public void WeekDays()
    {
        Console.WriteLine("Enter a number from 1 to 7:");
        int day = Convert.ToInt32(Console.ReadLine());

        switch (day)
        {
            case 1:
                Console.WriteLine("Monday");
                break;
            case 2:
                Console.WriteLine("Tuesday");
                break;
            case 3:
                Console.WriteLine("Wednesday");
                break;
            case 4:
                Console.WriteLine("Thursday");
                break;
            case 5:
                Console.WriteLine("Friday");
                break;
            case 6:
                Console.WriteLine("Saturday");
                break;
            case 7:
                Console.WriteLine("Sunday");
                break;
            default:
                Console.WriteLine("Invalid day");
                break;
        }
    }

    public void BankSystem()
    {
        decimal balance = 1000;

        Console.WriteLine("1. Check balance");
        Console.WriteLine("2. Deposit");
        Console.WriteLine("3. Withdraw");
        Console.WriteLine("Choose operation:");
        int operation = Convert.ToInt32(Console.ReadLine());

        switch (operation)
        {
            case 1:
                Console.WriteLine("Balance: " + balance + " GEL");
                break;
            case 2:
                Console.WriteLine("Enter amount:");
                decimal deposit = Convert.ToDecimal(Console.ReadLine());
                balance += deposit;
                Console.WriteLine("New balance: " + balance + " GEL");
                break;
            case 3:
                Console.WriteLine("Enter amount:");
                decimal withdrawal = Convert.ToDecimal(Console.ReadLine());

                if (balance >= withdrawal)
                {
                    balance -= withdrawal;
                    Console.WriteLine("New balance: " + balance + " GEL");
                }
                else
                {
                    Console.WriteLine("Insufficient balance");
                }
                break;
            default:
                Console.WriteLine("Invalid operation");
                break;
        }
    }

    public void CinemaTicketSystem()
    {
        Console.WriteLine("Enter age:");
        int age = Convert.ToInt32(Console.ReadLine());

        if (age < 0)
        {
            Console.WriteLine("Invalid age");
        }
        else
        {
            Console.WriteLine("Are you a student? true or false");
            bool isStudent = Convert.ToBoolean(Console.ReadLine());
            decimal ticketPrice = 20;
            decimal discount = 0;

            if (age >= 0 && age <= 6)
            {
                discount = 100;
            }
            else if (age >= 7 && age <= 17)
            {
                discount = 50;
            }
            else if (age >= 18 && isStudent)
            {
                discount = 20;
            }
            else
            {
                discount = 0;
            }

            decimal finalPrice = ticketPrice - (ticketPrice * discount / 100);

            Console.WriteLine("Ticket price: " + ticketPrice + " GEL");
            Console.WriteLine("Discount: " + discount + "%");
            Console.WriteLine("Final price: " + finalPrice + " GEL");
        }
    }

}
