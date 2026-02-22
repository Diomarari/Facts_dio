using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    class Tarea
    {
        public string nombre;
        public int duracion;

        public Tarea(string nombre, int duracion)
        {
            this.nombre = nombre;
            this.duracion = duracion;
        }

        public void Ejecutar()
        {
            Console.WriteLine("Iniciando tarea: " + nombre);
            Thread.Sleep(duracion * 1000);
            Console.WriteLine("Tarea terminada: " + nombre);
        }
    }

