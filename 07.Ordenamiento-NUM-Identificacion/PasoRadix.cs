using System;

namespace Programa7_RadixSort
{
    public class PasoRadix
    {
        public string Posicion { get; private set; }
        public long Divisor { get; private set; }
        public int[][] Cubetas { get; private set; }
        public int[] Resultado { get; private set; }

        public PasoRadix(string posicion, long divisor, int[][] cubetas, int[] resultado)
        {
            Posicion = posicion;
            Divisor = divisor;
            Cubetas = cubetas;

            Resultado = new int[resultado.Length];
            for (int i = 0; i < resultado.Length; i++)
            {
                Resultado[i] = resultado[i];
            }
        }
    }
}