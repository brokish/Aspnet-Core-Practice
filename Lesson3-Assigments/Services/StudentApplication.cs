namespace Lesson3_Assigments.Services;

public class StudentApplication
{
    List<string> studentList = new List<string>();
    List<int> studentScroe = new List<int>();

    public void StudentProgramRunner()
    {
        int menuChoice = 0;

        do
        {
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Show Students");
            Console.WriteLine("3. Show Scores");
            Console.WriteLine("4. Calculate Average Score");
            Console.WriteLine("5. Exit");
            Console.Write("Choose menu: ");

            try
            {
                menuChoice = int.Parse(Console.ReadLine() ?? "");

                if (menuChoice == 1)
                {
                    Console.Write("Enter student name: ");
                    string studentName = Console.ReadLine() ?? "";

                    Console.Write("Enter student score: ");
                    int score = int.Parse(Console.ReadLine() ?? "");

                    if (score < 0 || score > 100)
                    {
                        throw new ArgumentOutOfRangeException("Score must be between 0 and 100.");
                    }

                    studentList.Add(studentName);
                    studentScroe.Add(score);
                    Console.WriteLine("Student added.");
                }
                else if (menuChoice == 2)
                {
                    if (studentList.Count == 0)
                    {
                        Console.WriteLine("Student list is empty.");
                    }
                    else
                    {
                        foreach (var student in studentList)
                        {
                            Console.WriteLine(student);
                        }
                    }
                }
                else if (menuChoice == 3)
                {
                    if (studentScroe.Count == 0)
                    {
                        Console.WriteLine("Score list is empty.");
                    }
                    else
                    {
                        for (int i = 0; i < studentScroe.Count; i++)
                        {
                            Console.WriteLine(studentScroe[i]);
                        }
                    }
                }
                else if (menuChoice == 4)
                {
                    if (studentScroe.Count == 0)
                    {
                        Console.WriteLine("No scores to calculate average.");
                    }
                    else
                    {
                        int sum = 0;
                        for (int i = 0; i < studentScroe.Count; i++)
                        {
                            sum += studentScroe[i];
                        }

                        double average = (double)sum / studentScroe.Count;
                        Console.WriteLine("Average score: " + average);
                    }
                }
                else if (menuChoice == 5)
                {
                    Console.WriteLine("Program closed.");
                }
                else
                {
                    Console.WriteLine("Invalid menu choice.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter valid number.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }
        } while (menuChoice != 5);
    }
}
