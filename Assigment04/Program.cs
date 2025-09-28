using System;
using System.ComponentModel;
using System.Reflection;
using System.Threading.Channels;
using System.Xml.Linq;

namespace Assigment04
{
    internal class Program
    {
        static void PassByValue(int x)
        {
            x = x + 10;  
            Console.WriteLine("Inside Pass By Value, x = " + x);
        }

        static void PassByReference(ref int y)
        {
            y = y + 10; 
            Console.WriteLine("Inside Pass By Reference, y = " + y);
        }

        static void PassByValue(string[] arr)
        {
            arr[0] = "Changed"; 
            arr = new string[] { "New", "Array" }; 
        }

        static void PassByReference(ref string[] arr)
        {
            arr[0] = "Changed Again";  
            arr = new string[] { "Completely", "New", "Array" }; 
        }
        static void Calculate(int a, int b, int c, int d, out int sum, out int subtract)
        {
            sum = a + b + c + d;
            subtract = a - b - c - d;
        }
        static void SumOfDigits(int number)
        {
            int sum = 0;
            while (number > 0)
            {
                sum += number % 10; 
                number /= 10;       
            }
            Console.WriteLine("Sum of digits: " + sum);
        }
        static bool IsPrime(int number)
        {
            if (number <= 1)
                return false;

            for (int i = 2; i < number; i++)
            {
                if (number % i == 0)
                    return false; 
            }
            return true;
        }
        static void MinMaxArray(int[] arr, ref int min, ref int max)
        {
            min = arr[0];
            max = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < min)
                    min = arr[i];
                if (arr[i] > max)
                    max = arr[i];
            }
        }
        static void Factorial(int number)
        {
            long result = 1;

            for (int i = 1; i <= number; i++)
            {
                result *= i;
            }

            Console.WriteLine($"Factorial of {number} is {result}");
        }
        static void ChangeChar(string input, int position, char newChar)
        {
            if (position < 0 || position >= input.Length)
            {
                Console.WriteLine("Invalid position!");
            }

            char[] chars = input.ToCharArray(); 
            chars[position] = newChar;          
            Console.WriteLine(new string(chars));
        }

        static void Main(string[] args)
        {
            #region Question 1
            //1.Passing by Value
            //-   A copy of the variable is passed to the method.
            //-   Changes made inside the method do not affect the original variable.

            //2.Passing by Reference
            //-   The actual variable(memory reference) is passed to the method.
            //-   Changes made inside the method affect the original variable.

            //int num1 = 5;
            //int num2 = 5;

            //Console.WriteLine("Before PassByValue, num1 = " + num1);
            //PassByValue(num1);
            //Console.WriteLine("After PassByValue, num1 = " + num1);

            //Console.WriteLine("Before PassByReference, num2 = " + num2);
            //PassByReference(ref num2);
            //Console.WriteLine("After PassByReference, num2 = " + num2);
            #endregion
            #region Question 2
            // 1.passing reference type by value
            // -   a copy of the reference(pointer) is passed to the method.
            // -   you can modify the object’s contents(fields/ properties / elements) inside the method, and the changes will affect the original object.
            //-    but if you reassign the reference inside the method, it will not affect the original variable outside.

            //2.Passing Reference Type by Reference(ref)
            //-    A reference to the reference is passed.
            //-     You can modify the object’s contents AND also reassign the reference itself, and the change will be visible outside the method.
            //string[] myArray = { "A", "B", "C" };

            //Console.WriteLine("Before PassByValue: " + string.Join(", ", myArray));
            //PassByValue(myArray);
            //Console.WriteLine("After PassByValue: " + string.Join(", ", myArray));

            //Console.WriteLine("Before PassByReference: " + string.Join(", ", myArray));
            //PassByReference(ref myArray);
            //Console.WriteLine("After PassByReference: " + string.Join(", ", myArray));
            #endregion
            #region Question 3
            //Console.Write("Enter first number: ");
            //int.TryParse(Console.ReadLine(), out int num1); 

            //Console.Write("Enter second number: ");
            //int.TryParse(Console.ReadLine(), out int num2);

            //Console.Write("Enter third number: ");
            //int.TryParse(Console.ReadLine(), out int num3);

            //Console.Write("Enter fourth number: ");
            //int.TryParse(Console.ReadLine(), out int num4);
            //Calculate(num1, num2, num3, num4, out int sum, out int subtract);
            //Console.WriteLine($"Summation = {sum}");
            //Console.WriteLine($"Subtraction = {subtract}");
            #endregion
            #region Question 4
            //Console.WriteLine("Enter a number: ");
            //int.TryParse(Console.ReadLine(), out int number);
            //SumOfDigits(number);
            #endregion
            #region Question 5
            //Console.Write("Enter a number: ");
            //int.TryParse(Console.ReadLine(), out int num);
            //if (IsPrime(num))
            //    Console.WriteLine($"{num} is a prime number.");
            //else
            //    Console.WriteLine($"{num} is not a prime number.");
            #endregion
            #region Question 6
            //int[] numbers = { 7, 2, 9, 4, 1, 5 };
            //int min = 0, max = 0;
            //MinMaxArray(numbers, ref min, ref max);

            //Console.WriteLine($"Minimum value in array: {min}");
            //Console.WriteLine($"Maximum value in array: {max}");
            #endregion
            #region Question 7
            //Console.Write("Enter a number to calculate its factorial: ");
            //int.TryParse(Console.ReadLine(), out int num);
            //Factorial(num);
            #endregion
            #region Question 8
            //Console.Write("Enter a string: ");
            //string? input = Console.ReadLine();
            //Console.Write("Enter the position to change: ");    
            //int.TryParse(Console.ReadLine(), out int position);
            //Console.Write("Enter the new character: ");
            //char.TryParse(Console.ReadLine(), out char newChar);
            //ChangeChar(input, position, newChar);
            #endregion
            #region Question 9
            //Console.Write("Enter the size of the array: ");
            //int.TryParse(Console.ReadLine(), out int n);
            //int[] arr = new int[n];
            //int sum = 0;
            //Console.WriteLine("Enter the elements of the array:");
            //for (int i = 0; i < n; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out arr[i]);
            //    sum += arr[i]; 
            //}
            //Console.WriteLine($"The sum of all elements of the array is: {sum}");
            #endregion
            #region Question 10
            //Console.Write("Enter the size of the arrays: ");
            //int.TryParse(Console.ReadLine(), out int n);
            //int[] arr1 = new int[n];
            //int[] arr2 = new int[n];
            //int[] merged = new int[2 * n];
            //Console.WriteLine("Enter the elements of the first array:");
            //for(int i = 0; i < n; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out arr1[i]);
            //}
            //Console.WriteLine("Enter the elements of the second array:");
            //for (int i = 0; i < n; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out arr2[i]);
            //}
            //for (int i = 0; i < n; i++)
            //{
            //    merged[i] = arr1[i];
            //    merged[n + i] = arr2[i];
            //}
            //Array.Sort(merged);
            //Console.WriteLine("Merged array in ascending order:");
            //foreach (int val in merged)
            //{
            //    Console.Write(val + " ");
            //}
            #endregion
            #region Question 11
            // i don't know how to do this question
            #endregion
            #region Question 12
            //Console.Write("Enter the size of the array: ");
            //int.TryParse(Console.ReadLine(), out int n);
            //int[] arr = new int[n];
            //Console.WriteLine("Enter the elements of the array:");
            //for (int i = 0; i < n; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out arr[i]);
            //}
            //int max = arr[0];
            //int min = arr[0];

            //for (int i = 1; i < n; i++)
            //{
            //    if (arr[i] > max)
            //        max = arr[i];
            //    if (arr[i] < min)
            //        min = arr[i];
            //}

            //Console.WriteLine($"Maximum element = {max}");
            //Console.WriteLine($"Minimum element = {min}");
            #endregion
            #region Question 13
            //Console.WriteLine("Enter the size of the array: ");
            //int.TryParse(Console.ReadLine(), out int size);
            //int[] arr = new int[size];

            //Console.WriteLine("Enter the elements of the array:");
            //for (int i = 0; i < size; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out arr[i]);
            //}

            //int largest = arr[0];
            //int secondLargest = arr[0];

            //foreach (int num in arr)
            //{
            //    if (num > largest)
            //    {
            //        secondLargest = largest;
            //        largest = num;
            //    }
            //    else if (num > secondLargest && num < largest)
            //    {
            //        secondLargest = num;
            //    }
            //}
            //Console.WriteLine("The second largest element is: " + secondLargest);

            #endregion
            #region Question 14
            //Console.WriteLine("Enter the size of the array: ");
            //int.TryParse(Console.ReadLine(), out int n);
            //int[] arr = new int[n];

            //Console.WriteLine("Enter the elements of the array:");
            //for (int i = 0; i < n; i++)
            //{
            //    arr[i] = int.Parse(Console.ReadLine());
            //}

            //int maxDistance = -1;


            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = i + 1; j < n; j++)
            //    {
            //        if (arr[i] == arr[j])
            //        {
            //            int distance = j - i - 1;
            //            if (distance > maxDistance)
            //            {
            //                maxDistance = distance;
            //            }
            //        }
            //    }
            //}
            #endregion
            #region Question 15
            //Console.Write("Enter a sentence: ");
            //string input = Console.ReadLine();
            //string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            //Array.Reverse(words);
            //Console.WriteLine(string.Join(" ", words));
            #endregion
            #region Question 16
            //Console.Write("Enter number of rows: ");
            //int.TryParse(Console.ReadLine(), out int rows);
            //Console.Write("Enter number of columns: ");
            //int.TryParse(Console.ReadLine(), out int cols);
            //int[,] arr1 = new int[rows, cols];
            //int[,] arr2 = new int[rows, cols];

            //Console.WriteLine("Enter elements for the first array:");
            //for (int i = 0; i < rows; i++)
            //{
            //    for (int j = 0; j < cols; j++)
            //    {
            //        Console.Write($"Element [{i},{j}]: ");
            //        int.TryParse(Console.ReadLine(), out arr1[i, j]);
            //    }
            //}

            //for (int i = 0; i < rows; i++)
            //{
            //    for (int j = 0; j < cols; j++)
            //    {
            //        arr2[i, j] = arr1[i, j];
            //    }
            //}

            //Console.WriteLine("The Second Array (Copied from First):");
            //for (int i = 0; i < rows; i++)
            //{
            //    for (int j = 0; j < cols; j++)
            //    {
            //        Console.Write(arr2[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}
            #endregion
            #region Question 17
            Console.WriteLine("Enter the size of the array: ");
            int.TryParse(Console.ReadLine(), out int n);
            int[] arr = new int[n];

            Console.WriteLine("Enter the elements of the array:");
            for (int i = 0; i < n; i++)
            {
                int.TryParse(Console.ReadLine(), out arr[i]);
            }
            Console.WriteLine("Array in Reverse Order:");
            for (int i = n - 1; i >= 0; i--)
            {
                Console.Write(arr[i] + " ");
            }
            #endregion



        }
    }
}
