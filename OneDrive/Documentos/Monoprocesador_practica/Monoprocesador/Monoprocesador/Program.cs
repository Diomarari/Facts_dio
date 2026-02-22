using System;
class Program
{
    static void Main()
    {
        Monoprocesador mp = new Monoprocesador();

        mp.AgregarTarea(new Tarea("Tarea 1 de electiva1: practica de pipeline", 2));
        mp.AgregarTarea(new Tarea("Tarea 2 programación web: tarea de cv con css, html y js", 3));
        mp.AgregarTarea(new Tarea("Tarea 3 base de datos avanzada: Stored Procedures ", 1));

        mp.EjecutarTodo();

        Console.ReadLine();
    }
}