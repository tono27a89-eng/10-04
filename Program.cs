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
           Dictionary<int,string>postal=new Dictionary<int,string>();
            int opcion;
            int codigo;
            string ciudad;
            do
            {
                Console.WriteLine("1. ingresar ciudad");
                Console.WriteLine("2. ver ciudad");
                Console.WriteLine("0. salir");
                int.TryParse(Console.ReadLine(), out opcion);
                switch (opcion)
                {
                    case 1:
                        for (int i = 0; i < 5; i++)
                        {
                            Console.WriteLine($"Ingrese codigo de la ciudad No. {i+1} de 5");
                            int.TryParse(Console.ReadLine(), out codigo);
                            if (postal.ContainsKey(codigo))
                            {
                                Console.WriteLine("codigo ya ingresado");
                                i--;

                            }
                            else
                            {
                                Console.WriteLine("ingrese nombre de ciudad:");
                                ciudad= Console.ReadLine();
                                postal.Add(codigo, ciudad);

                            }
                        }
                        break;
                    case 2:
                        bool validar=false;
                        while (validar != true)
                        {


                            Console.WriteLine("ingrese el codigo de la ciudad que desea ver");
                            int.TryParse(Console.ReadLine(), out codigo);
                            if (postal.ContainsKey(codigo))
                            {
                                Console.WriteLine("la ciudad es:" + postal[codigo]);
                                validar = true;
                            }
                            else
                            {
                                Console.WriteLine("ingrese valor valido");
                            }
                        }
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
