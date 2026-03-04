using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10__04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Cree un diccionario de tipo int, string y agregue 5 ciudades con su respectivo código. Luego muestre una ciudad usando su clave.");
            do
            {
                Console.WriteLine("1. ingresar estudiante");
                Console.WriteLine("2. ver estudiantes");
                Console.WriteLine("0. salir");
                int.TryParse(Console.ReadLine(), out opcion);
                switch (opcion)
                {
                    case 1:




                        Console.WriteLine($"Ingrese nombre de estudiantes");
                        nombre = Console.ReadLine();
                        if (estudiantes.ContainsKey(nombre))
                        {
                            Console.WriteLine("nombre ya ingresado ingrese otro");


                        }
                        else
                        {
                            Console.WriteLine("ingrese notas:");
                            double.TryParse(Console.ReadLine(), out notas);
                            estudiantes.Add(nombre, notas);

                        }

                        break;
                    case 2:
                        Console.WriteLine("ingrese el nombre que desea ver notas");
                        nombre = Console.ReadLine();
                        Console.WriteLine("la nota de " + nombre + " es:" + estudiantes[nombre]);


                        break;
                    default:
                        Console.WriteLine("ingrese valor valido");
                        break;
                }

            }
            while (opcion != 0);
            Console.WriteLine("hasta luego");
        }
    }
}
