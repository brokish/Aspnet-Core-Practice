using Lesson4_Assigments.Services;

ArrayAssigments arrayAssigments = new ArrayAssigments();
ListAssigments listAssigments = new ListAssigments();

Random rnd = new Random();
int[] numberMassive = new int[10];

for (int i = 0; i < numberMassive.Length; i++)
{
    numberMassive[i] = rnd.Next(1, 100);
}

Console.WriteLine("Numbers: " + string.Join(", ", numberMassive));

//Task 1
arrayAssigments.BubbleSort(numberMassive);
Console.WriteLine("Bubble sort: " + string.Join(", ", numberMassive));

//Task 2
arrayAssigments.Reverse(numberMassive);
Console.WriteLine("Reverse: " + string.Join(", ", numberMassive));

int[] numbers = { 1, 2, 3, 2 };

//Task 3
Console.WriteLine("First index of 2: " + arrayAssigments.IndexOf(numbers, 2));

//Task 4
Console.WriteLine("Last index of 2: " + arrayAssigments.LastIndexOf(numbers, 2));

//Task 5
arrayAssigments.Resize(ref numbers, 6);
Console.WriteLine("Resize: " + string.Join(", ", numbers));

//Task 6
int[] oddNumbers = arrayAssigments.FindAllOddElementsInArray(numberMassive);
Console.WriteLine("Odd numbers count: " + oddNumbers.Length);
Console.WriteLine("Odd numbers: " + string.Join(", ", oddNumbers));

List<int> numberList = new List<int> { 10, 20, 30, 40, 20 };

//List Task 2
listAssigments.RemoveAt(ref numberList, 2);
Console.WriteLine("Remove at index 2: " + string.Join(", ", numberList));

//List Task 3
listAssigments.Remove(ref numberList, 20);
Console.WriteLine("Remove 20: " + string.Join(", ", numberList));

//List Task 4
Console.WriteLine("Contains 40: " + listAssigments.Contains(numberList, 40));
