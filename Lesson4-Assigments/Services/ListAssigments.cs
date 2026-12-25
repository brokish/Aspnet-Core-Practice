namespace Lesson4_Assigments.Services;

public class ListAssigments
{
    public void RemoveAt(ref List<int> numbers, int index)
    {
        if (index < 0 || index >= numbers.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        List<int> newNumbers = new List<int>(new int[numbers.Count - 1]);
        int j = 0;

        for (int i = 0; i < numbers.Count; i++)
        {
            if (i != index)
            {
                newNumbers[j] = numbers[i];
                j++;
            }
        }

        numbers = newNumbers;
    }

    public bool Remove(ref List<int> numbers, int number)
    {
        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] == number)
            {
                RemoveAt(ref numbers, i);
                return true;
            }
        }

        return false;
    }

    public bool Contains(List<int> numbers, int number)
    {
        foreach (int item in numbers)
        {
            if (item == number)
            {
                return true;
            }
        }

        return false;
    }
}
