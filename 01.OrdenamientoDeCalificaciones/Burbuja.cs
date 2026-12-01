using System;

namespace Programa1_Calificacion
{
    public class Burbuja
    {
        public int Comparaciones { get; private set; }
        public int Intercambios { get; private set; }
        public int Pasadas { get; private set; }

        public Estudiante[] Ordenar(Estudiante[] original, bool ascendente)
        {
            Comparaciones = 0;
            Intercambios = 0;
            Pasadas = 0;

            int n = original.Length;

            Estudiante[] datos = new Estudiante[n];
            for (int i = 0; i < n; i++)
            {
                datos[i] = original[i];
            }

            for (int i = 0; i < n - 1; i++)
            {
                bool huboIntercambio = false;
                Pasadas++;

                for (int j = 0; j < n - 1 - i; j++)
                {
                    Comparaciones++;

                    bool fueraDeOrden;
                    if (ascendente)
                        fueraDeOrden = datos[j].Calificacion > datos[j + 1].Calificacion;
                    else
                        fueraDeOrden = datos[j].Calificacion < datos[j + 1].Calificacion;

                    if (fueraDeOrden)
                    {
                        Estudiante temporal = datos[j];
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