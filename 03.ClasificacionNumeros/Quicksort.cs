using System;
using System.Collections.Generic;
using System.Text;

namespace Programa3_Quicksort
{
    public class Quicksort
    {
        public int Comparaciones { get; private set; }
        public int Intercambios { get; private set; }
        public int Particiones { get; private set; }
        public int LlamadasRecursivas { get; private set; }   
        public int ProfundidadMaxima { get; private set; }    
        public List<string> Traza { get; private set; }

        private int[] datos;
        private bool registrarTraza;

        public Quicksort()
        {
            Traza = new List<string>();
        }

        public int[] Ordenar(int[] original, bool registrarTraza)
        {
            Comparaciones = 0;
            Intercambios = 0;
            Particiones = 0;
            LlamadasRecursivas = 0;
            ProfundidadMaxima = 0;
            Traza = new List<string>();
            this.registrarTraza = registrarTraza;

            datos = new int[original.Length];
            for (int i = 0; i < original.Length; i++)
            {
                datos[i] = original[i];
            }

            Ordenar(0, datos.Length - 1, 1);

            return datos;
        }

        private void Ordenar(int bajo, int alto, int nivel)
        {
            if (nivel > ProfundidadMaxima)
                ProfundidadMaxima = nivel;

            if (bajo < alto)
            {
                string antes = null;
                int valorPivote = datos[alto];

                if (registrarTraza)
                    antes = Estado(bajo, alto, -1);

                int posicionPivote = Particionar(bajo, alto);

                if (registrarTraza)
                {
                    Traza.Add($"Partición {Particiones} (nivel {nivel}) - rango [{bajo}..{alto}] - pivote: {valorPivote}");
                    Traza.Add($"   antes:   {antes}");
                    Traza.Add($"   después: {Estado(bajo, alto, posicionPivote)}");
                    Traza.Add($"   el {valorPivote} quedó en su posición final: {posicionPivote}");
                    Traza.Add("");
                }

                LlamadasRecursivas++;
                Ordenar(bajo, posicionPivote - 1, nivel + 1);

                LlamadasRecursivas++;
                Ordenar(posicionPivote + 1, alto, nivel + 1);
            }
        }

        private int Particionar(int bajo, int alto)
        {
            Particiones++;

            int pivote = datos[alto];
            int i = bajo - 1;  

            for (int j = bajo; j < alto; j++)
            {
                Comparaciones++;

                if (datos[j] <= pivote)
                {
                    i++;
                    Intercambiar(i, j);
                }
            }

            Intercambiar(i + 1, alto);

            return i + 1;
        }

        private void Intercambiar(int a, int b)
        {
            if (a == b)
                return;  

            int temporal = datos[a];
            datos[a] = datos[b];
            datos[b] = temporal;

            Intercambios++;
        }

        private string Estado(int bajo, int alto, int posicionPivote)
        {
            StringBuilder texto = new StringBuilder();

            for (int k = 0; k < datos.Length; k++)
            {
                if (k == bajo)
                    texto.Append("[ ");

                if (k == posicionPivote)
                    texto.Append("(" + datos[k] + ") ");
                else
                    texto.Append(datos[k] + " ");

                if (k == alto)
                    texto.Append("] ");
            }

            return texto.ToString().TrimEnd();
        }
    }
}
