
//Implement a function that computes the difference
//between two lists. The function should remove all occurrences
//of elements from the first list (a) that are present in the second list
//(b). The order of elements in the first list should be preserved in the result.

// File: Array calc\Program.cs
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // Implement a function that computes the difference between two lists.
    //static List<int> ArrayDiff(List<int> a, List<int> b)
    //{
    //    if (a == null) return new List<int>();
    //    if (b == null || b.Count == 0) return new List<int>(a);
    //    var setB = new HashSet<int>(b);
    //    return a.Where(x => !setB.Contains(x)).ToList();
    //}

    //static void Main()
    //{
    //    List<int> numbers = new List<int>(); // or: List<int> numbers = new(); in C# 9+
    //    var result = ArrayDiff(new List<int> { 1, 2, 2, 3, 4 }, new List<int> { 2, 4 });
    //    Console.WriteLine(string.Join(",", result)); // prints "1,3"
    //}

    static void Main()
    {
        Console.Write("Enter numbers for the first list, separated by commas:");
        string firstInput = Console.ReadLine();
        List<int> listOfFirstNumbers = firstInput.Split(',').Select(int.Parse).ToList();

        Console.Write("Enter numbers for the second list, separated by commas:");
        string secondInput = Console.ReadLine();
        List<int> listOfsecondNumbers = secondInput.Split(',').Select(int.Parse).ToList();

        ArrayDifference(listOfFirstNumbers, listOfsecondNumbers);
    }
        static bool ArrayDifference(List<int> listOfFirstNumbers, List<int> listOfSecondNumbers)
        {
            //var result = new List<int>();
            List<int> result = new List<int>();

            for (int i = 0; i < listOfFirstNumbers.Count; i++)
            {
                if (!listOfSecondNumbers.Contains(listOfFirstNumbers[i]))
                {
                    result.Add(listOfFirstNumbers[i]);
                }
            }

            Console.Write("Result: " + string.Join(",", result));
            return true;

        }
    }
