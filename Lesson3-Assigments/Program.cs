using System.Text;
using Lesson3_Assigments.Services;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

CyclesAssigments cyclesAssigments = new CyclesAssigments();
NumberGame numberGame = new NumberGame();
StudentApplication studentApplication = new StudentApplication();

//Task 1-2
// cyclesAssigments.SumNumbersFromOneToN();

//Task 3
// cyclesAssigments.StudentList();

//Task 4
// cyclesAssigments.AuthSystem();

//Task 5
// numberGame.Play();

//Task 6
// cyclesAssigments.ArithmeticOperator();

//Task 7
// numberGame.ArrayElementsTask();

//Task 8
// cyclesAssigments.StarTriangle();

//Task 9
// cyclesAssigments.MultiplicationTable();

//task10
// studentApplication.StudentProgramRunner();
Random rnd = new Random();


int[] numberMassive = new int[10];

for (int i = 0; i < numberMassive.Length; i++)
{
    numberMassive[i] = rnd.Next(1, 100);
    Console.WriteLine(numberMassive[i]);
}

