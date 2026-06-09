using System;

class Program
{
    static void Main()
    {
        int[] arreglo = new int[5];

        for (int i = 0; i < 5; i++)
        {
            Console.Write("Ingrese Numero: ");
            arreglo[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Elementos del arreglo:");
        for (int i = 0; i < arreglo.Length; i++)
        {
            Console.WriteLine(arreglo[i]);
        }

        Console.WriteLine("El arreglo es de tamaño: " + arreglo.Length);

        Console.Write("Numero a buscar: ");
        int num = int.Parse(Console.ReadLine());

        int contador = 0;

        for (int i = 0; i < arreglo.Length; i++)
        {
            if (arreglo[i] == num)
            {
                contador++;
            }
        }

        if (contador == 0)
        {
            Console.WriteLine("No encontrado");
        }
        else if (contador == 1)
        {
            Console.WriteLine("Encontrado una vez");
        }
        else
        {
            Console.WriteLine("Hay " + contador + " números encontrados iguales");
        }
    }
}