using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace AgenciaViajes.Converters
{
    /// <summary>Devuelve un color de fondo según el precio del viaje.</summary>
    public class PrecioABrushConverter : IValueConverter
    {
        private static readonly Brush Barato = Crear("#CDEFD8");   // verde suave
        private static readonly Brush Medio = Crear("#FFE9B8");    // ámbar suave
        private static readonly Brush Caro = Crear("#F8CFCF");     // rojo suave

        private static Brush Crear(string hex)
        {
            SolidColorBrush pincel = (SolidColorBrush)new BrushConverter().ConvertFromString(hex);
            pincel.Freeze();
            return pincel;
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double precio = value is double ? (double)value : 0;
            if (precio < 600) return Barato;
            if (precio < 1500) return Medio;
            return Caro;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
