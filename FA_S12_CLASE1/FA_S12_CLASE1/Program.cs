using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FA_S12_CLASE1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Cantidad de estudiantes: ");
            int n = int.Parse(Console.ReadLine());
            string[] nom = new string[n];
            int[] nota1=new int[n];
            int[] nota2 = new int[n];
            int opcion;
            do
            {
                Console.WriteLine("(1)Generar (2)Mostrar (3)Ordenar (4)Modificar (5)Insertar (6)Eliminar (0)Salir->");
                opcion = int.Parse(Console.ReadLine());
                Menu(opcion, ref nota1,ref nota2,ref nom);
            } while (opcion != 0);
        }
        static void Menu(int opcion, ref int[] a, ref int []b, ref string[]nom)
        {
            switch (opcion)
            {
                case 1: Generar(a,b,nom); break;
                case 2: Mostrar(a,b,nom); break;
                case 3: Ordenar(a,nom); break;
                case 4: Modificar(a,nom); break;
                case 5: Insertar(ref a,ref nom); break;
                case 6: Eliminar(ref a, ref nom); break;
                case 0: Console.WriteLine("Saliendo..."); break;
                default: Error(); break;
            }
        }
        static void Generar(int[]a, int[] b, string[]nom)
        {
            Random num = new Random();
            for (int i = 0; i < a.Length; i++)
            {
                Console.Write("Nombre:");
                nom[i] = Console.ReadLine();
                a[i] = num.Next(21);
                b[i] = num.Next(21);
            }
        }
        static void Mostrar(int[] a, int[] b, string[] nom) 
        {
             Console.WriteLine("\nPos\tNombre\t\tNota1\tNota2\tProm\tCondición");

            for (int i = 0; i < a.Length; i++)
            {
                double promedio = (a[i] + b[i]) / 2.0;

                string condicion;

                if (promedio >= 11)
                    condicion = "Aprobado";
                else
                    condicion = "Desaprobado";

                Console.WriteLine(
                    i + "\t" +
                    nom[i] + "\t\t" +
                    a[i] + "\t" +
                    b[i] + "\t" +
                    promedio.ToString("0.0") + "\t" +
                    condicion);
            }
        }
        static void Ordenar(int[] a, string[] nom) //Array.Sorth(a)
        {
            for (int i = a.Length;i >= 0; i--)
            {
                for (int j = 0; j < i-1; j++)
                {
                    if (a[j] > a[j+1])
                    {
                        int aux=a[j];
                        a[j] = a[j+1];
                        a[j+1] = aux;
                        string aux1 = nom[j];
                        nom[j] = nom[j + 1];
                        nom[j+1] = aux1;
                    }
                }
            }
        }
        static void Modificar(int[] a, string[] nom) 
        {
            Random num = new Random();
            Console.Write("Posición a modificar:");
            int pos = int.Parse(Console.ReadLine());
            a[pos] = num.Next(21);
        }
        static void Insertar(ref int[]a, ref string[]nom) 
        {
            Random num = new Random();
            Console.Write("Posición a insertar: ");
            int pos = int.Parse(Console.ReadLine());
            if (pos >= 0 && pos <= a.Length)
            {
                Array.Resize(ref a, a.Length + 1);
                Array.Resize(ref nom,nom.Length + 1);
                for (int i = a.Length - 1; i > pos; i--)
                {
                    a[i] = a[i - 1];
                    nom[i] = nom[i - 1];
                }
                    a[pos] = num.Next(21);
                    Console.Write("Nombre: ");
                nom[pos] = Console.ReadLine();  
            }else Error();
        }
        static void Eliminar(ref int[] a, ref string[]nom) 
        {
            Console.Write("Posición a eliminar: ");
            int pos = int.Parse(Console.ReadLine());
            if (pos >= 0 && pos < a.Length)
            {
                for (int i = pos; i < a.Length - 1; i++)
                {
                    a[i] = a[i + 1];
                    nom[i] = nom[i + 1];
                }
                Array.Resize(ref a, a.Length - 1);
                Array.Resize(ref nom, nom.Length - 1);
            }
            else Error();
        }
        static void Error(){ Console.WriteLine("Valor u opcion no válida"); }
    }
}
