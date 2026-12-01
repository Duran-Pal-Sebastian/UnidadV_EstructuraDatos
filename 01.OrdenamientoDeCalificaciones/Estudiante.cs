using System;
using System.Globalization;

namespace Programa1_Calificacion
{
    public class Estudiante
    {
        public string Nombre { get; private set; }
        public double Calificacion { get; private set; }

        public Estudiante(string nombre, double calificacion)
        {
            Nombre = nombre;
            Calificacion = calificacion;
        }

        public string CalificacionTexto
        {
            get { return Calificacion.ToString("0.0", CultureInfo.InvariantCulture); }
        }

        public override string ToString()
        {
            return $"{Nombre} - {CalificacionTexto}";
        }
    }
}