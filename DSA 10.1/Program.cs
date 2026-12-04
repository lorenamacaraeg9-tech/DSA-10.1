
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Random random = new Random();

        Console.Write("Enter first number: ");
        int n1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter second number: ");
        int n2 = Convert.ToInt32(Console.ReadLine());

        HashSet<int> A = new HashSet<int>();
        HashSet<int> B = new HashSet<int>();

        // Generate Set A
        while (A.Count < n1)
        {
            A.Add(random.Next(0, 10));
        }

        // Generate Set B
        while (B.Count < n2)
        {
            B.Add(random.Next(0, 10));
        }

        Console.WriteLine("\nSet A: " + string.Join(", ", A));
        Console.WriteLine("Set B: " + string.Join(", ", B));

        int choice;

        do
        {
            Console.WriteLine("\n--- CHOOSE OPERATION ---");
            Console.WriteLine("[1] Union");
            Console.WriteLine("[2] Intersection");
            Console.WriteLine("[3] Difference");
            Console.WriteLine("[4] Symmetric Difference");
            Console.WriteLine("[5] Exit");

            Console.Write("Enter your choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Union: " +
                        string.Join(", ", A.Union(B)));
                    break;

                case 2:
                    Console.WriteLine("Intersection: " +
                        string.Join(", ", A.Intersect(B)));
                    break;

                case 3:
                    Console.WriteLine("Difference (A-B): " +
                        string.Join(", ", A.Except(B)));
                    break;

                case 4:
                    Console.WriteLine("Symmetric Difference: " +
                        string.Join(", ", A.Except(B)
                        .Union(B.Except(A))));
                    break;

                case 5:
                    Console.WriteLine("Exiting program...");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

        } while (choice != 5);
    }
}
