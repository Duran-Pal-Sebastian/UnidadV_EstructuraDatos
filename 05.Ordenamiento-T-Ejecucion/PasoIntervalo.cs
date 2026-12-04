using System;

namespace Programa5_ShellSort
{
    public class PasoIntervalo
    {
        public int Intervalo { get; private set; }
        public int Comparaciones { get; private set; }
        public int Movimientos { get; private set; }
        public double[] Estado { get; private set; }

        public PasoIntervalo(int intervalo, int comparaciones, int movimientos, double[] datos)
        {
            Intervalo = intervalo;
            Comparaciones = comparaciones;
            Movimientos = movimientos;

            Estado = new double[datos.Length];
            for (int i = 0; i < datos.Length; i++)
            {
                Estado[i] = datos[i];
            }
        }
    }
}