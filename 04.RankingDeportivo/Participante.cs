using System;
using System.Globalization;

namespace Programa4_RankingDeportivo
{
    public class Participante
    {
        public string Nombre { get; private set; }
        public double Puntuacion { get; private set; }

        public Participante(string nombre, double puntuacion)
        {
            Nombre = nombre;
            Puntuacion = puntuacion;
        }

        public string PuntuacionTexto
        {
            get { return Puntuacion.ToString("0.##", CultureInfo.InvariantCulture); }
        }

        public override string ToString()
        {
            return $"{Nombre} - {PuntuacionTexto}";
        }
    }
}
