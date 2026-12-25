namespace Lesson4_Assigments.Services;

public class ArrayAssigments
{
    public void BubbleSort(int[] numbers)
    {
        for (int i = 0; i < numbers.Length - 1; i++)
        {
            for (int j = 0; j < numbers.Length - i - 1; j++)
            {
                if (numbers[j] > numbers[j + 1])
                {
                    int temp = numbers[j];
                    numbers[j] = numbers[j + 1];
                    numbers[j + 1] = temp;
                }
            }
        }
    }

    public void Reverse(int[] numbers)
    {
        for (int i = 0; i < numbers.Length / 2; i++)
        {
            int lastIndex = numbers.Length - 1 - i;
            int temp = numbers[i];
            numbers[i] = numbers[lastIndex];
            numbers[lastIndex] = temp;
        }
    }

    public int IndexOf(int[] numbers, int number)
    {
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] == number)
            {
                return i;
            }
        }

        return -1;
    }

    public int LastIndexOf(int[] numbers, int number)
    {
        for (int i = numbers.Length - 1; i >= 0; i--)
        {
            if (numbers[i] == number)
            {
                return i;
            }
        }

        return -1;
    }

    public void Resize(ref int[] numbers, int size)
    {
        if (size < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(size));
        }

        int[] newNumbers = new int[size];

        for (int i = 0; i < numbers.Length && i < size; i++)
        {
            newNumbers[i] = numbers[i];
        }

        numbers = newNumbers;
    }

    public int[] FindAllOddElementsInArray(int[] numbers)
    {
        int oddCount = 0;

        foreach (int number in numbers)
        {
            if (number % 2 != 0)
            {
                oddCount++;
            }
        }

        int[] oddNumbers = new int[oddCount];
        int index = 0;

        foreach (int number in numbers)
        {
            if (number % 2 != 0)
            {
                oddNumbers[index] = number;
                index++;
            }
        }

        return oddNumbers;
    }
}
