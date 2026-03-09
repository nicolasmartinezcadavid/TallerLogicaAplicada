using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter value for m: ");
        int m = int.Parse(Console.ReadLine());

        Console.Write("Enter value for n: ");
        int n = int.Parse(Console.ReadLine());

        Console.Write("Enter value for p: ");
        int p = int.Parse(Console.ReadLine());

        int[,] A = new int[m, n];
        int[,] B = new int[n, p];
        int[,] C = new int[m, p];

        // Fill matrix A
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                A[i, j] = (i + 1) * j;
            }
        }

        // Fill matrix B
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < p; j++)
            {
                B[i, j] = (j + 1) * i;
            }
        }

        // Multiply matrices
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < p; j++)
            {
                for (int k = 0; k < n; k++)
                {
                    C[i, j] += A[i, k] * B[k, j];
                }
            }
        }

        // Print matrix A
        Console.WriteLine("\n*** A ***");
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write(A[i, j] + " ");
            }
            Console.WriteLine();
        }

        // Print matrix B
        Console.WriteLine("\n*** B ***");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < p; j++)
            {
                Console.Write(B[i, j] + " ");
            }
            Console.WriteLine();
        }

        // Print matrix C
        Console.WriteLine("\n*** C ***");
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < p; j++)
            {
                Console.Write(C[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}