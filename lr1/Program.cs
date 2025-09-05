using System;
using System.Linq;
namespace lr1
{
  class lr1
  { 
    static void Main(){
        Random rand = new Random();
        Console.WriteLine("Введите размер массива");
        int n =Convert.ToInt32(Console.ReadLine());
        int[] a = new int[n];
        int maxvalue=0;
        int minvalue=100000;
        int diff;
        int summ=0;
        for (int i = 0; i < a.Length; i++)
        {
            a[i] = rand.Next(0, 100);
            Console.WriteLine(a[i]);
        }
        for (int i = 0; i < a.Length; i++)
        {
            if (maxvalue < a[i])
            {
                maxvalue = a[i];
            }
        }
        for (int i = 0; i < a.Length; i++)
        {
            if (minvalue > a[i])
            {
                minvalue = a[i];
            }
        }
        Console.WriteLine($"максимальное число равно={maxvalue}");
        Console.WriteLine($"минимальное число равно={minvalue}");
        diff = maxvalue - minvalue;
        Console.WriteLine($"Разница равна={diff}");
        Console.WriteLine("Введите размер двумерного массива");
        Console.WriteLine("Количество строк");
        int k = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Количество столбцов");
        int l =Convert.ToInt32(Console.ReadLine());
        int[,] b = new int[k,l];
        for (int i = 0; i < k; i++)
        {
        
            for (int j = 0; j < l; j++)
            {
            
                b[i, j] = rand.Next(0, 1000);
                Console.Write(b[i, j] + " ");
                    summ =summ+b[i,j];
            }
        
            Console.WriteLine(); //Дальше уже не знаю,мне нужно подсчитать сумму всех строк по отдельности? Сумму вообще всех элементов?
        }
                int numRows = b.GetLength(0); // Количество строк
                int numCols = b.GetLength(1); // Количество столбцов
                int[] columnSums = new int[numCols];
    
    for (int j = 0; j < numCols; j++) // Внешний цикл: перебираем столбцы
    {
        for (int i = 0; i < numRows; i++) // Внутренний цикл: перебираем строки
    {
        columnSums[j] += b[i, j];
       
    }
     Console.WriteLine($"сумма элементов столбца {j+1} {columnSums[j]}");
}
        Console.WriteLine($"сумма всех элементов {summ} ");

        Console.ReadLine();

        }
    }
}
