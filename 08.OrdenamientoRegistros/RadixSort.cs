using System;
using System.Collections.Generic;

namespace Programa8_RadixVentas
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

        // Ordenar
        public Venta[] Ordenar(Venta[] original, int cantidad)
        {
            Pasadas = 0;
            Distribuciones = 0;
            ComparacionesParaMayor = 0;
            Pasos = new List<PasoRadix>();

            Venta[] datos = new Venta[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                datos[i] = original[i];
            }

            if (cantidad == 0)
                return datos;

            int mayor = datos[0].Folio;
            for (int i = 1; i < cantidad; i++)
            {
                ComparacionesParaMayor++;

                if (datos[i].Folio > mayor)
                    mayor = datos[i].Folio;
            }

            Queue<Venta>[] cubetas = new Queue<Venta>[10];
            for (int d = 0; d < 10; d++)
            {
                cubetas[d] = new Queue<Venta>();
            }

            long divisor = 1;

            do
            {
                for (int i = 0; i < cantidad; i++)
                {
                    int digito = (int)((datos[i].Folio / divisor) % 10);
                    cubetas[digito].Enqueue(datos[i]);
                    Distribuciones++;
                }

                int[][] foliosCubetas = new int[10][];
                for (int d = 0; d < 10; d++)
                {
                    foliosCubetas[d] = Folios(cubetas[d].ToArray());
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

                Pasos.Add(new PasoRadix(NombresPosicion[Pasadas], divisor, foliosCubetas, Folios(datos)));
                Pasadas++;

                divisor *= 10;
            } while (mayor / divisor > 0);

            return datos;
        }

        // Folios
        private static int[] Folios(Venta[] ventas)
        {
            int[] folios = new int[ventas.Length];

            for (int i = 0; i < ventas.Length; i++)
            {
                folios[i] = ventas[i].Folio;
            }

            return folios;
        }
    }
}