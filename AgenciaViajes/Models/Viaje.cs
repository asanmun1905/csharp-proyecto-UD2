using System;

namespace AgenciaViajes.Models
{
    /// <summary>Tabla secundaria (lado "N"): cada viaje pertenece a un destino.</summary>
    public class Viaje
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int DestinoId { get; set; }          // Clave foránea -> Destinos.Id
        public string DestinoNombre { get; set; }   // Solo para mostrar (viene del JOIN)
        public double Precio { get; set; }
        public DateTime Fecha { get; set; }         // Fecha de salida
        public int DuracionDias { get; set; }
        public int Plazas { get; set; }
    }
}
