using System;

namespace Programa2_Inventario
{
    public class Burbuja
    {
        public int Comparaciones { get; private set; }
        public int Intercambios { get; private set; }
        public int Pasadas { get; private set; }

        public Producto[] Ordenar(Producto[] original, int cantidad)
        {
            Comparaciones = 0;
            Intercambios = 0;
            Pasadas = 0;

            Producto[] datos = new Producto[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                datos[i] = original[i];
            }

            for (int i = 0; i < cantidad - 1; i++)
            {
                bool huboIntercambio = false;
                Pasadas++;

                for (int j = 0; j < cantidad - 1 - i; j++)
                {
                    Comparaciones++;

                    if (datos[j].Precio > datos[j + 1].Precio)
                    {
                        Producto temporal = datos[j];
                        datos[j] = datos[j + 1];
                        datos[j + 1] = temporal;

                        Intercambios++;
                        huboIntercambio = true;
                    }
                }

                if (!huboIntercambio)
                    break;
            }

            return datos;
        }
    }
}