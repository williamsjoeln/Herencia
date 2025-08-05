using Herencia.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Persona persona = new Persona(1, "0930833991", "Williams Joel", "Navarrete Merino", 30, "Centavo");

            Empleado empleado = new Empleado(1, "0930833991", "Williams Joel", "Navarrete Merino", 30, "Centavo", "Lider de Desarrollo", 1000);
            Console.WriteLine("Empleado");
            Console.WriteLine("Id: " + empleado.Id);
            Console.WriteLine("Cédula: " + empleado.Cedula);
            Console.WriteLine("Nombres: " + empleado.Nombres);
            Console.WriteLine("Apellidos: " + empleado.Apellidos);
            Console.WriteLine("Edad: " + empleado.Edad);
            Console.WriteLine("Color: " + empleado.Color);
            Console.WriteLine("Cargo: " + empleado.Cargo);
            Console.WriteLine("Salario: " + empleado.Salario);
            Console.ReadKey();

            Estudiante estudiante = new Estudiante(2, "0930833991", "Williams Joel", "Navarrete Merino", 30, "Centavo", "Desarrollo de Software", 8);
            Console.WriteLine("Estudiante");
            Console.WriteLine("Id: " + estudiante.Id);
            Console.WriteLine("Cédula: " + estudiante.Cedula);
            Console.WriteLine("Nombres: " + estudiante.Nombres);
            Console.WriteLine("Apellidos: " + estudiante.Apellidos);
            Console.WriteLine("Edad: " + estudiante.Edad);
            Console.WriteLine("Color: " + estudiante.Color);
            Console.WriteLine("Cargo: " + estudiante.Carrera);
            Console.WriteLine("Salario: " + estudiante.Promedio);
            Console.ReadKey();
        }
    }
}