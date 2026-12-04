using System;
using System.Collections.Generic;

namespace Programa5_ShellSort
{
    public class ShellSort
    {
        public int Comparaciones { get; private set; }
        public int Movimientos { get; private set; }
        public List<PasoIntervalo> Pasos { get; private set; }

        public ShellSort()
        {
            Pasos = new List<PasoIntervalo>();
        }

        // IntervalosShell (n/2, n/4, ... , 1)
        public static int[] IntervalosShell(int n)
        {
            List<int> intervalos = new List<int>();

            for (int intervalo = n / 2; intervalo > 0; intervalo /= 2)
            {
                intervalos.Add(intervalo);
            }

            return intervalos.ToArray();
        }

        // IntervalosKnuth (..., 40, 13, 4, 1)
        public static int[] IntervalosKnuth(int n)
        {
            List<int> ascendentes = new List<int>();
            int h = 1;
            ascendentes.Add(h);

            while (h < n / 3)
            {
                h = 3 * h + 1;
                ascendentes.Add(h);
            }

            int[] intervalos = new int[ascendentes.Count];
            for (int i = 0; i < intervalos.Length; i++)
            {
                intervalos[i] = ascendentes[ascendentes.Count - 1 - i];
            }

            return intervalos;
        }

        // Ordenar (con el último intervalo en 1; si solo se usa el 1, equivale a inserción simple)
        public double[] Ordenar(double[] original, int[] intervalos)
        {
            Comparaciones = 0;
            Movimientos = 0;
            Pasos = new List<PasoIntervalo>();

            int n = original.Length;
            double[] datos = new double[n];
            for (int i = 0; i < n; i++)
            {
                datos[i] = original[i];
            }

            foreach (int intervalo in intervalos)
            {
                int comparacionesAntes = Comparaciones;
                int movimientosAntes = Movimientos;

                for (int i = intervalo; i < n; i++)
                {
                    double temporal = datos[i];
                    int j = i;

                    while (j >= intervalo)
                    {
                        Comparaciones++;

                        if (datos[j - intervalo] > temporal)
                        {
                            datos[j] = datos[j - intervalo];
                            Movimientos++;
                            j -= intervalo;
                        }
                        else
                        {
                            break;
                        }
                    }

                    if (j != i)
                    {
                        datos[j] = temporal;
                        Movimientos++;
                    }
                }

                Pasos.Add(new PasoIntervalo(intervalo,
                                            Comparaciones - comparacionesAntes,
                                            Movimientos - movimientosAntes,
                                            datos));
            }

            return datos;
        }
    }
}