// See https://aka.ms/new-console-template for more information
using System.Reflection.Emit;
using System;
/*
Question 1: Palindrome Check
Write a C# console application that takes a list of words as input and outputs the number of words that are palindromes (i.e., read the same forward and backward).

Example:
Input: madam hello level world
Output: 2

Question 2: Recursion
Create a recursive function in C# that calculates 
the sum of all elements in an integer array. 
Test the function in a console application.

Example:
Input: 1 2 3 4 5
Output: 15

Question 3: Array Logic
Write a C# console application that takes an array of integers as input, calculates the average, and outputs the sum of numbers at even indices (0-based) that exceed the average.

Example:
Input: 1 2 3 4 5
Output: 5
*/

//class Recursion
{
    //  static void Main()
    //   {
    // Console.Write("Enter a list of numbers seperating them with comma(,): ");
    //int[] numbers = Console.ReadLine().Split(' ').ToList();
    //Array listOfNumber = Array.ConvertAll()
    //int[] numbers = Array.ConvertAll(Console.ReadLine().Split(','), int.Parse);
    /*int[] numbers = Console.ReadLine()
                    .Split(',')
                    .Select(int.Parse)
                    .ToArray(); 
    int result = SumArray(numbers, 0);
    Console.WriteLine($"The sum of the numbers are: {result} ");

      static int SumArray(int[] numbers, int index)
{
    if (index == numbers.Length)
    {
        return 0;
    }
    else
    {
        //int numbersAdded = numbers.IndexOf(index);
        int numbersAdded = numbers[index];
        int increment = SumArray(numbers, index +1);
        int total = numbersAdded + increment;
        return total;
    }
}
}
}*/

    /*string input = Console.ReadLine();
    string[] parts = input.Split(',');

    int[] numbers = new int[parts.Length];
    for (int i = 0; i < parts.Length; i++)
    {
        numbers[i] = int.Parse(parts[i]);
    }

    int result = SumArray(numbers, 0);
    Console.WriteLine($"The sum of the numbers are: {result}");
}

static int SumArray(int[] numbers, int index)
{
    if (index == numbers.Length)
    {
        return 0;
    }
    else
    {
        int numbersAdded = numbers[index];
            int increment = SumArray(numbers, index + 1);
        int total = numbersAdded + increment;
        return total;
    }
}
}*/


    //PALINDROME
    /* Console.WriteLine("Enter words: ");
     string[] words = Console.ReadLine().Split(',');

     int count = 0;
    { 
         Console.WriteLine($"The count is {count} "); }
    bool IsPalindrome(string word)
    {
     // words = {"apple","madam", "level","python"}

     int left = 0;
     int right = word.Length - 1;

     while (left < right)
     {
         if (word[left] != word[right])
         {
             return false;
         }
         else
         {
             left++;
             right--;
         }
     }

     return true;
    }*/

    //Console.Write("Enter words: ");
    /*string input = Console.ReadLine();

    string[] words = input.Split(' ');*/


    //RECURSIVE
    /*int SumArray(int[] arr, int index)
       {
           if (index == arr.Length)
               return 0;

           return arr[index] + SumArray(arr, index + 1);
       }
           Console.Write("Enter numbers: ");
           string input = Console.ReadLine();

           int[] arr = Array.ConvertAll(input.Split(' '), int.Parse);

           int result = SumArray(arr, 0);

           Console.WriteLine("Sum = " + result);*/

    /*long SumArray(long[] arr, long index)
       {
           if (index == arr.Length)
               return 0;

           return arr[index] + SumArray(arr, index + 1);
       }
           Console.Write("Enter numbers: ");
           string input = Console.ReadLine();

           long[] arr = Array.ConvertAll(input.Split(' '), long.Parse);

           long result = SumArray(arr, 0);

           Console.WriteLine("Sum = " + result);*/


    //ARRAY LOGIC
    Console.Write("Enter numbers: ");

    string input = Console.ReadLine();

    // Convert input into array
    int[] arr = Array.ConvertAll(input.Split(' '), int.Parse);

    // ---- Step 1: Calculate average ----
    int sum = 0;
    foreach (int n in arr)
        sum += n;
    double convertedNum = Convert.ToDouble(sum);
    //double average = (double)sum / arr.Length;
    double average = convertedNum / arr.Length;

    // ---- Step 2 & 3: Even indices + greater than average ----
    int result = 0;

    for (int i = 0; i < arr.Length; i += 2) // jump by 2 → 0,2,4,...
    {
        if (arr[i] > average)
            result += arr[i];
    }

    // ---- Step 4: Output ----
    Console.WriteLine(result);
}
//PALINDROME 
/*bool IsPalindrome(string word)
{
    word = word.ToLower();

    int left = 0;
    int right = word.Length - 1;

    while (left < right)
    {
if (word[left] != word[right])
            return false;

left++;
right--;
    }
    return true;
}

Console.Write("Enter words: ");
string input = Console.ReadLine();

string[] words = input.Split(' ');

int count  = 0;

foreach (string w in words)
{
    if (IsPalindrome(w))
        count++;
}

Console.WriteLine(count);*/

/*Console.Write("Enter words: ");
string input = Console.ReadLine();

string[] words  = input.Split(' ');

Console.WriteLine(input);

foreach (string word in words)
{
    if (IsPalindrome(word))
    {
        Console.WriteLine($"Yes! {word} is a palindrome.");
    }
    else
    {
        Console.WriteLine($"No! {word} is not a palindrome.");
    }

    bool IsPalindrome(string word)
    {
        word = word.ToLower();

        int left = 0;
        int right = word.Length - 1;

        while (left < right)
        {
            if (word[left] != word[right])
                return false;

            left++;
            right--;
        }
        return true;

    }
}*/
/*Console.WriteLine("Enter numbers: ");
string input = Console.ReadLine();

int[] arr = Array.ConvertAll(input.Split(' '), int.Parse);
int sum = 0 ;

Console.WriteLine("Enter the target number:");
int target = int.Parse(Console.ReadLine());

Console.WriteLine("Indices of target: ");
bool first = true;

for (int i = 0; i < arr.Length; i++)
{
    if (arr[i] == target)
    {
        sum += i;

        if (!first)
            Console.Write(", ");
            Console.Write(i);
            first = false;
    }
}
Console.WriteLine();
Console.WriteLine("Sum of indices: " + sum);*/

//Recursion
/*Console.Write("Enter numbers: ");
string input = Console.ReadLine();

int[] arr = Array.ConvertAll(input.Split(' '), int.Parse);

int sum = SumArray(arr, 0);
Console.WriteLine("Sum of all elements: " + sum);
int SumArray(int[] arr, int index)
{
    if (index >= arr.Length)
        return 0;

    return arr[index] + SumArray(arr, index + 1);
}
*/
/*
Console.Write("Enter numbers: ");
string input = Console.ReadLine();

int[] arr = Array.ConvertAll(input.Split(' '), int.Parse);
int sum  = 0;

for (int i = 0; i < arr. Length; i++)
{
    sum += arr[i];
}

Console.WriteLine("Sum = " + sum);

Console.WriteLine();
Console.Write("Enter your target number: ");
int target = int.Parse(Console.ReadLine());

bool first = true;
for (int i = 0; i < arr.Length; i++)
{
    if (arr[i] == target)
    {
        if (!first)
        {
            Console.Write(", ");
        }
        
        Console.Write(i);
        first = false;
    }
}
*/







