using System;
using System.Collections.Generic;
using System.Text;

namespace Evaluacion_1.Back
{
    public class Empleado : IPersona
    {
        public string? DNI { get; set; }
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? CUIL { get; set; }

        public void MostrarInformacion()
        {
            Console.WriteLine($"ID: {Id}, CUIL: {CUIL}, Nombre: {Nombre}");
        }

        public class EmpleadoGenerico<T> where T : IPersona
        {
            public void MostrarInformacion(T persona)
            {
                persona.MostrarInformacion();
                Console.WriteLine($"id, {persona.Id}, DNI, {persona.DNI}, Nombre, {persona.Nombre}");
            }




        }
    }
}
