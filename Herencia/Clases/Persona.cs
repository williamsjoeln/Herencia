using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia.Clases
{
    public class Persona
    {
        private int id;
        private string cedula;
        private string nombres;
        private string apellidos;
        private int edad;
        private string color;

        public Persona(int id, string cedula, string nombres, string apellidos, int edad, string color)
        {
            this.id = id;
            this.cedula = cedula;
            this.nombres = nombres;
            this.apellidos = apellidos;
            this.edad = edad;
            this.color = color;
            
        }

        public int Id { get => id; }
        public string Cedula { get => cedula; }
        public string Nombres { get => nombres; }
        public string Apellidos { get => apellidos; }
        public int Edad { get => edad; }
        public string Color { get => color; }
    }
}