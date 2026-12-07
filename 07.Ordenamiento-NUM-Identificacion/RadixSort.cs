using System;
using System.Collections.Generic;

namespace Programa7_RadixSort
{
    public class RadixSort
    {
        public static readonly string[] NombresPosicion =
        {
            "Unidades", "Decenas", "Centenas", "Millares", "Decenas de millar",
            "Centenas de millar", "Millones", "Decenas de millón", "Centenas de millón", "Miles de millón"
        };

        public int Pasadas { get; private set; }
        public int Distribuciones { get; private set; }
        public int ComparacionesParaMayor { get; private set; }
        public List<PasoRadix> Pasos { get; private set; }

        public RadixSort()
        {
            Pasos = new List<PasoRadix>();
        }

        
        public int[] Ordenar(int[] original)
        {
            Pasadas = 0;
            Distribuciones = 0;
            ComparacionesParaMayor = 0;
            Pasos = new List<PasoRadix>();

            int n = original.Length;
            int[] datos = new int[n];
            for (int i = 0; i < n; i++)
            {
                datos[i] = original[i];
            }

            if (n == 0)
                return datos;

            
            int mayor = datos[0];
            for (int i = 1; i < n; i++)
            {
                ComparacionesParaMayor++;

                if (datos[i] > mayor)
                    mayor = datos[i];
            }

            Queue<int>[] cubetas = new Queue<int>[10];
            for (int d = 0; d < 10; d++)
            {
                cubetas[d] = new Queue<int>();
            }

            long divisor = 1;

            do
            {
                for (int i = 0; i < n; i++)
                {
                    int digito = (int)((datos[i] / divisor) % 10);
                    cubetas[digito].Enqueue(datos[i]);
                    Distribuciones++;
                }

                int[][] fotoCubetas = new int[10][];
                for (int d = 0; d < 10; d++)
                {
                    fotoCubetas[d] = cubetas[d].ToArray();
                }

                int indice = 0;
                for (int d = 0; d < 10; d++)
                {
                    while (cubetas[d].Count > 0)
                    {
                        datos[indice] = cubetas[d].Dequeue();
                        indice++;
                    }
                }

                Pasos.Add(new PasoRadix(NombresPosicion[Pasadas], divisor, fotoCubetas, datos));
                Pasadas++;

                divisor *= 10;
            } while (mayor / divisor > 0);

            return datos;
        }
    }
}