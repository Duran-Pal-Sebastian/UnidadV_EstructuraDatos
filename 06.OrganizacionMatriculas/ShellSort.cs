using System;
using System.Collections.Generic;

namespace Programa6_Matriculas
{
    public class ShellSort
    {
        public int Comparaciones { get; private set; }
        public int Movimientos { get; private set; }
        public int[] Intervalos { get; private set; }

        public ShellSort()
        {
            Intervalos = new int[0];
        }

        // Ordenar
        public long[] Ordenar(long[] original)
        {
            Comparaciones = 0;
            Movimientos = 0;

            int n = original.Length;
            long[] datos = new long[n];
            for (int i = 0; i < n; i++)
            {
                datos[i] = original[i];
            }

            Intervalos = CalcularIntervalos(n);

            foreach (int intervalo in Intervalos)
            {
                for (int i = intervalo; i < n; i++)
                {
                    long temporal = datos[i];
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
            }

            return datos;
        }

        // CalcularIntervalos
        private static int[] CalcularIntervalos(int n)
        {
            List<int> intervalos = new List<int>();

            for (int intervalo = n / 2; intervalo > 0; intervalo /= 2)
            {
                intervalos.Add(intervalo);
            }

            return intervalos.ToArray();
        }
    }
}