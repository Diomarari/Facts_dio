using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    class Monoprocesador
    {
        public List<Tarea> listaTareas = new List<Tarea>();

        public void AgregarTarea(Tarea t)
        {
            listaTareas.Add(t);
            Console.WriteLine(" la tarea agregada: " + t.nombre);
        }

        public void EjecutarTodo()
        {
            Console.WriteLine("\nComenzando la ejecucion");

            for (int i = 0; i < listaTareas.Count; i++)
            {
                listaTareas[i].Ejecutar();
            }

            Console.WriteLine("\nTodas las tareas terminaron.");
        }
    }
