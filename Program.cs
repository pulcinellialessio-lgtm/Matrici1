namespace Matrici1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] M = { { 5, 4 }, { 7, 4 }, { 1, 12 } };
            int[,] L = new int[M.GetLength(0), M.GetLength(1)];
            int somma = 0, a = 0, min = 10000000, max = -1000000;
            double media = 0;
            bool dentro = false;

            Console.WriteLine("dimmi un numero");
            int num = Convert.ToInt32(Console.ReadLine());

            for(int i = 0; i <  M.GetLength(0); i++)
            {
                for(int j = 0; j < M.GetLength(1); j++)
                {
                    somma = somma + M[i, j];
                    a++;
                    if (M[i,j] < min)
                    {
                        min = M[i,j];
                    }

                    if(M[i,j] > max)
                    {
                        max = M[i,j];
                    }

                    if (M[i,j] == num)
                    {
                        dentro = true;
                    }
                }
            }

            Console.WriteLine("La somma è:" + somma);
            media = somma / a;
            Console.WriteLine("La media è:" + media);
            Console.WriteLine("Il numero piu piccolo è:" + min);
            Console.WriteLine("Il numero piu grande è:" + max);

            if(dentro == true)
            {
                Console.WriteLine("Il numero inserito è all'interno della matrice");
            }
            else
            {
                Console.WriteLine("Il numero inserito non è all'interno della matrice");
            }

            for(int i = 0; i < M.GetLength(0); i++)
            {
                for(int j = 0; j < M.GetLength(1); j++)
                {
                    L[i,j] = M[i,j];
                    Console.Write(L[i,j]);
                    Console.Write(" ");
                }

                Console.WriteLine();
                
            }
        }
    }
}
