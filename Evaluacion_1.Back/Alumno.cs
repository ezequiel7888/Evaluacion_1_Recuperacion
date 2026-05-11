using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Evaluacion_1.Back
{
    public class Alumno : Persona
    {
        public string Materia { get; set; }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Materia: {Materia}");
        }

        //1.1- Generar una clase genérica de T, donde T es de tipo Interfase IPersona
//1.2. Generar en ella un método MostrarInformacion que recibe como argumento T e imprime en consola Id, DNI, Nombre
//2 - En la clase main de program.cs
//2.1-Instanciar un objeto de cada una de las tres clases
//2.2 - Instaciar la clase generica con cada uno de los objetos instanciados en 2.1-.
//2.3-Ejecutar el método MostrarInformacion() en cada uno de objetos instanciados en 2.2-.
    }
}
