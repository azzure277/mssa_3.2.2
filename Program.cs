using System;

namespace mssa_3._2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int size;
            do
            {
                Console.Write("Input the size of the square matrix (less than 5): ");
            } while (!int.TryParse(Console.ReadLine(), out size) || size < 1 || size >= 5);

            int[,] matrix1 = new int[size, size];
            int[,] matrix2 = new int[size, size];
            int[,] sumMatrix = new int[size, size];

            Console.WriteLine("\nInput elements in the first matrix:");
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Console.Write($"element - [{i}],[{j}] : ");
                    while (!int.TryParse(Console.ReadLine(), out matrix1[i, j])) 
                    {
                        Console.Write("Invalid input. Please enter an integer: ");
                    }  
                }
            }

            Console.WriteLine("\nInput elements in the second matrix:");
            for (int i = 0; i < size; i++) 
            {
                for (int j = 0; j < size; j++) 
                {
                    Console.Write($"element - [{i}],[{j}] : ");
                    while (!int.TryParse(Console.ReadLine(), out matrix2[i, j]))
                    {
                        Console.Write("Invalid input. Please enter an integer: ");
                    }
                }
            }

            // Matrix addition
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    sumMatrix[i, j] = matrix1[i, j] + matrix2[i, j];
                }
            }

            // Display matrices
            Console.WriteLine("\nThe First matrix is:");
            PrintMatrix(matrix1, size);

            Console.WriteLine("\nThe Second matrix is:");
            PrintMatrix(matrix2, size);

            Console.WriteLine("\nThe Addition of two matrix is:");
            PrintMatrix(sumMatrix, size);
        }

        static void PrintMatrix(int[,] matrix, int size)
        {
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
