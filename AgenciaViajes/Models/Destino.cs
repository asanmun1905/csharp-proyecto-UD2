namespace AgenciaViajes.Models
{
    /// <summary>Tabla principal (lado "1" de la relación 1:N).</summary>
    public class Destino
    {
        public int Id { get; set; }
        public string Nombre { get; set; }      // Ciudad o lugar (ej. "París")
        public string Pais { get; set; }
        public string Continente { get; set; }

        /// <summary>Texto que se ve en las listas: "París (Francia)".</summary>
        public string Etiqueta
        {
            get { return Nombre + " (" + Pais + ")"; }
        }
    }
}
