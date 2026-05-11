namespace Evaluacion_1.Back
{
    public interface IPersona
    {
        string DNI { get; set; }
        int Id { get; set; }
        string Nombre { get; set; }

        void MostrarInformacion();
    }
}