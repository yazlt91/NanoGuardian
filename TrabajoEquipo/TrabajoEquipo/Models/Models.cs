namespace NanoGuardian.Models
{
    public class Alerta
    {
        public string Tipo { get; set; } = "Caída";
        public string Paciente { get; set; } = "Usuario";
        public string Ubicacion { get; set; } = "Desconocida";
        public DateTime FechaHora { get; set; } = DateTime.Now;
    }
}