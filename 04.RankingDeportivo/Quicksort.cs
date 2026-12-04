using System;

namespace Programa4_RankingDeportivo
{
    public class Quicksort
    {
        public int Comparaciones { get; private set; }
        public int Intercambios { get; private set; }

        private Participante[] datos;

        // Ordenar (devuelve una copia ordenada de mayor a menor)
        public Participante[] Ordenar(Participante[] original, int cantidad)
        {
            Comparaciones = 0;
            Intercambios = 0;

            datos = new Participante[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                datos[i] = original[i];
            }

            Ordenar(0, cantidad - 1);

            return datos;
        }

        // Ordenar (llamada recursiva)
        private void Ordenar(int bajo, int alto)
        {
            if (bajo < alto)
            {
                int posicionPivote = Particionar(bajo, alto);

                Ordenar(bajo, posicionPivote - 1);
                Ordenar(posicionPivote + 1, alto);
            }
        }

        // Particionar (se compara la puntuación, se mueve el participante completo)
        private int Particionar(int bajo, int alto)
        {
            double pivote = datos[alto].Puntuacion;
            int i = bajo - 1;

            for (int j = bajo; j < alto; j++)
            {
                Comparaciones++;

                if (datos[j].Puntuacion >= pivote)
                {
                    i++;
                    Intercambiar(i, j);
                }
            }

            Intercambiar(i + 1, alto);

            return i + 1;
        }

        // Intercambiar
        private void Intercambiar(int a, int b)
        {
            if (a == b)
                return;

            Participante temporal = datos[a];
            datos[a] = datos[b];
            datos[b] = temporal;

            Intercambios++;
        }
    }
}
