using System;

namespace Matrici1
{
    internal class Program
    {
        static float somma(int[,] matrice)
        {
            float somma = 0;
            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for (int j = 0; j < matrice.GetLength(1); j++)
                {
                    somma = somma + matrice[i, j];
                }
            }

            return somma;
        } 
        static float media(int[,] matrice)
        {
            float media = 0;
            int a = 0;

            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for (int j = 0; j < matrice.GetLength(1); j++)
                {
                    a++;
                }
            }

            media = somma(matrice) / a;
            return media;
        }
        static int min(int[,] matrice)
        {
            int min = 10000000;

            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for (int j = 0; j < matrice.GetLength(1); j++)
                {
                    if (matrice[i, j] < min)
                    {
                        min = matrice[i, j];
                    }
                }
            }

            return min;
        }
        static int max( int[,] matrice)
        {
            int max = -100000;

            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for (int j = 0; j < matrice.GetLength(1); j++)
                {
                    if (matrice[i, j] > max)
                    {
                        max = matrice[i, j];
                    }
                }
            }

            return max;
        }
        static bool trovato(int[,] matrice)
        {
            bool trovato = false;

            Console.Write("dimmi un numero");
            int num = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for (int j = 0; j < matrice.GetLength(1); j++)
                {
                    
                    if (matrice[i, j] == num)
                    {
                        trovato = true;
                    }
                }
            }

            return trovato;
        }

        static int[,] copia(int[,] matrice)
        {
            int[,] L = new int[matrice.GetLength(0), matrice.GetLength(1)];

            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for (int j = 0; j < matrice.GetLength(1); j++)
                {
                    L[i, j] = matrice[i, j];
                }
            }

            return L;
        }
        static void Main(string[] args)
        {
            int[,] M = { { 5, 4 }, { 7, 4 }, { 1, 12 } };
            int[,] L = copia(M);

            Console.WriteLine(somma(M));
            Console.WriteLine(media(M));
            Console.WriteLine(min(M));
            Console.WriteLine(max(M));
            
            if(trovato(M) == true) {

                Console.WriteLine("Il numero inserito è presente nella matrice");
            }
            else
            {
                Console.WriteLine("Il numero inserito non è presente nella matrice");

            }

            for(int i = 0; i < M.GetLength(0); i++)
            {
                for( int j = 0; j <  M.GetLength(1); j++)
                {
                    Console.Write(L[i, j]);
                    Console.Write(" ");
                }
                Console.WriteLine();
            }
        }
    }
}
