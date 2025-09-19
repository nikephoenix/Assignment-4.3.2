// See https://aka.ms/new-console-template for more information

// Write a program in C# Sharp to count the frequency of each element of an array.

// Test Data :
// Input the number of elements to be stored in the array :3
// Input 3 elements in the array :
// element - 0 : 25
// element - 1 : 12
// element - 2 : 43
// Expected Output :
// Frequency of all elements of array :
// 25 occurs 1 times
// 12 occurs 1 times
// 43 occurs 1 times

using System;
using System.Collections.Generic;

class ArrayFrequency
{
    static void Main()
    {
        Console.Write("Input the number of elements to be stored in the array: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] arr = new int[n];

        // Read array elements
        for (int i = 0; i < n; i++)
        {
            Console.Write($"element - {i} : ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Dictionary to store frequency
        Dictionary<int, int> frequency = new Dictionary<int, int>();

        // Count occurrences
        foreach (int num in arr)
        {
            if (frequency.ContainsKey(num))
            {
                frequency[num]++; // increment count if already present
            }
            else
            {
                frequency[num] = 1; // first occurrence
            }
        }

        // Print result
        Console.WriteLine("\nFrequency of all elements of array:");
        foreach (var kvp in frequency)
        {
            Console.WriteLine($"{kvp.Key} occurs {kvp.Value} times");
        }
    }
}



