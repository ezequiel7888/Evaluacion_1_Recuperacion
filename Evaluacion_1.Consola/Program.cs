using Evaluacion_1.Back;
using static Evaluacion_1.Back.Empleado;

Console.WriteLine("Solución del ejercicio");
Console.WriteLine("----------------------");

Empleado empleado = new Empleado
{
    CUIL = "20-12345678-9",
    Id = 1,
    DNI = "12345678",
    Nombre = "Juan Pérez"
};
empleado.MostrarInformacion();

//EmpleadoGenerico persona = new EmpleadoGenerico(T )
//{
//    persona.Id,
//    persona.DNI,
//    persona.Nombre,
//    persona.CUIL
//};