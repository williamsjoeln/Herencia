using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia.Clases
{
    public class Empleado : Persona
    {
        private string cargo;
        private decimal salario;
        public Empleado(int id, string cedula, string nombres, string apellidos, int edad, string color, string cargo, decimal salario) : base(id, cedula, nombres, apellidos, edad, color)
        {
            this.cargo = cargo;
            this.salario = salario;
        }
        public string Cargo { get => cargo; }
        public decimal Salario { get => salario; }

    }
}