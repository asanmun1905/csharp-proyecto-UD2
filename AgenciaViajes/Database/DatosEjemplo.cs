namespace AgenciaViajes.Database
{
    /// <summary>Datos de ejemplo: solo se insertan si la base de datos está vacía.</summary>
    public static class DatosEjemplo
    {
        // Nombre, País, Continente
        public static readonly (string Nombre, string Pais, string Continente)[] Destinos =
        {
            ("París", "Francia", "Europa"),
            ("Roma", "Italia", "Europa"),
            ("Lisboa", "Portugal", "Europa"),
            ("Tokio", "Japón", "Asia"),
            ("Bangkok", "Tailandia", "Asia"),
            ("Nueva York", "Estados Unidos", "América del Norte"),
            ("Cancún", "México", "América del Norte"),
            ("Marrakech", "Marruecos", "África"),
            ("Sídney", "Australia", "Oceanía"),
        };

        // Nombre, posición del destino en la lista de arriba (empieza en 0), precio, fecha, días, plazas
        public static readonly (string Nombre, int DestinoIndice, double Precio, string Fecha, int Dias, int Plazas)[] Viajes =
        {
            ("Escapada romántica a París", 0, 689.0, "2027-02-12", 4, 12),
            ("París y Versalles en familia", 0, 1150.0, "2027-04-05", 6, 20),
            ("Roma clásica", 1, 540.0, "2027-03-19", 4, 15),
            ("Roma y Nápoles", 1, 980.0, "2027-05-10", 7, 18),
            ("Fin de semana en Lisboa", 2, 320.0, "2027-02-26", 3, 25),
            ("Lisboa y Sintra", 2, 450.0, "2027-06-04", 4, 14),
            ("Japón esencial", 3, 2890.0, "2027-04-02", 10, 10),
            ("Tokio y Kioto en flor de cerezo", 3, 3350.0, "2027-03-28", 12, 8),
            ("Tailandia exprés", 4, 1290.0, "2027-01-30", 8, 16),
            ("Bangkok y las islas", 4, 1890.0, "2027-07-12", 11, 12),
            ("Nueva York en Navidad", 5, 1650.0, "2027-12-20", 6, 14),
            ("La Gran Manzana en 5 días", 5, 1320.0, "2027-05-21", 5, 22),
            ("Caribe todo incluido", 6, 1780.0, "2027-08-09", 9, 30),
            ("Riviera Maya", 6, 1450.0, "2027-09-14", 8, 24),
            ("Marrakech y el desierto", 7, 610.0, "2027-03-06", 5, 18),
            ("Australia al completo", 8, 3480.0, "2027-10-03", 15, 6),
        };
    }
}
