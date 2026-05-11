namespace Evaluacion_1.Back
{
    public class Persona : IPersona
    {
        public int Id { get; set; }
        public string DNI { get; set; }
        public string Nombre { get; set; }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"ID: {Id}, DNI: {DNI}, Nombre: {Nombre}");
        }
    }
}
