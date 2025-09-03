using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S3miercoles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Solicidar e imprimir el nombre, la edad
            //y la estatura de un alumno
            //ademas mostar en que año nacio
            //Entrada (declarar variables)
            string nombre; //nombre : juan perez
            int edad, aino; //edad : 20 
            float estatura;//estatura : 1.78


            //Proceso (logica)
            Console.WriteLine("Ingrese su nombre: ");
            nombre = Console.ReadLine();
            Console.Beep(400,500);
            Console.WriteLine("Ingrese su edad: ");
            edad = int.Parse(Console.ReadLine());
            Console.Beep(1000, 700);
            Console.WriteLine("Ingrese su estatura: ");
            estatura = float.Parse(Console.ReadLine());
            Console.Beep(600, 400);
            aino = DateTime.Now.Year - edad;
           
            //Salida (Mostar los resultados)
            Console.WriteLine("Su nombre es: " + nombre);
            Console.WriteLine("Su edad es: " + edad);
            Console.WriteLine("Su estatura es: " + estatura);
            Console.WriteLine("El año que nacio es: " + aino);

            Console.ReadKey();
        }
    }
}
