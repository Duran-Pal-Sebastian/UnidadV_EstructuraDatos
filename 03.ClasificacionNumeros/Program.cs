using System;

namespace Programa3_Quicksort
{
    internal class Program
    {
        const int Cantidad = 20;

        static int[] numeros = null;
        static Quicksort quicksort = new Quicksort();

        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("=== CLASIFICACIÓN DE NÚMEROS CON QUICKSORT ===");
                Console.WriteLine($"Lista cargada: {(numeros != null ? "sí (" + Cantidad + " números)" : "no")}");
                Console.WriteLine();
                Console.WriteLine($"1. Capturar {Cantidad} números enteros");
                Console.WriteLine($"2. Generar {Cantidad} números aleatorios");
                Console.WriteLine($"3. Generar {Cantidad} números ya ordenados (peor caso)");
                Console.WriteLine("4. Mostrar lista actual");
                Console.WriteLine("5. Ordenar con Quicksort");
                Console.WriteLine("0. Salir");

                opcion = LeerEntero("Seleccione una opción: ");
                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        Capturar();
                        break;
                    case 2:
                        GenerarAleatorios();
                        break;
                    case 3:
                        GenerarOrdenados();
                        break;
                    case 4:
                        MostrarLista();
                        break;
                    case 5:
                        Ordenar();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        Pausa();
                        break;
                }
            } while (opcion != 0);
        }

        // =============== LECTURA SEGURA ===============

        static void Pausa()
        {
            Console.WriteLine();
            Console.WriteLine("Presiona una tecla para continuar...");
            Console.ReadKey();
        }

        static int LeerEntero(string mensaje)
        {
            int valor;
            Console.Write(mensaje);

            while (!int.TryParse(Console.ReadLine(), out valor))
            {
                Console.Write("Dato no válido, intenta de nuevo: ");
            }

            return valor;
        }

        // =============== OPCIONES ===============

        static void Capturar()
        {
            int[] nueva = new int[Cantidad];

            Console.WriteLine($"Captura {Cantidad} números enteros:");

            for (int i = 0; i < Cantidad; i++)
            {
                nueva[i] = LeerEntero($"Número {i + 1} de {Cantidad}: ");
            }

            numeros = nueva;

            Console.WriteLine();
            Console.WriteLine("Lista capturada.");
            Pausa();
        }

        static void GenerarAleatorios()
        {
            Random azar = new Random();
            int[] nueva = new int[Cantidad];

            for (int i = 0; i < Cantidad; i++)
            {
                nueva[i] = azar.Next(1, 101);   // 1 a 100
            }

            numeros = nueva;

            Console.WriteLine($"Se generaron {Cantidad} números aleatorios (1 a 100):");
            Console.WriteLine(Texto(numeros));
            Pausa();
        }

        // Lista ya ordenada: es el PEOR caso del pivote "último elemento"
        static void GenerarOrdenados()
        {
            int[] nueva = new int[Cantidad];

            for (int i = 0; i < Cantidad; i++)
            {
                nueva[i] = (i + 1) * 5;
            }

            numeros = nueva;

            Console.WriteLine($"Se generó una lista de {Cantidad} números ya ordenados:");
            Console.WriteLine(Texto(numeros));
            Console.WriteLine();
            Console.WriteLine("Con esta lista Quicksort tiene su peor caso. Ordénala y compara los conteos");
            Console.WriteLine("con los de una lista aleatoria.");
            Pausa();
        }

        static void MostrarLista()
        {
            if (numeros == null)
            {
                Console.WriteLine("No hay lista. Captura o genera una primero.");
                Pausa();
                return;
            }

            Console.WriteLine("LISTA ACTUAL");
            Console.WriteLine(Texto(numeros));
            Pausa();
        }

        static void Ordenar()
        {
            if (numeros == null)
            {
                Console.WriteLine("No hay lista. Captura o genera una primero.");
                Pausa();
                return;
            }

            Console.Write("¿Mostrar el paso a paso de las particiones? (s/n): ");
            string respuesta = Console.ReadLine();
            bool traza = respuesta != null && respuesta.Trim().ToLower() == "s";

            int[] ordenados = quicksort.Ordenar(numeros, traza);

            Console.WriteLine();

            if (traza)
            {
                Console.WriteLine("PASO A PASO");
                Console.WriteLine("[ ] = rango que se está ordenando    ( ) = pivote ya colocado");
                Console.WriteLine(new string('-', 70));

                foreach (string linea in quicksort.Traza)
                {
                    Console.WriteLine(linea);
                }

                Console.WriteLine(new string('-', 70));
                Console.WriteLine();
            }

            Console.WriteLine("ANTES DEL ORDENAMIENTO");
            Console.WriteLine(Texto(numeros));
            Console.WriteLine();
            Console.WriteLine("DESPUÉS DEL ORDENAMIENTO (Quicksort, ascendente)");
            Console.WriteLine(Texto(ordenados));

            MostrarConteos();
            Pausa();
        }

        static void MostrarConteos()
        {
            int n = numeros.Length;

            Console.WriteLine();
            Console.WriteLine("CONTEO DEL ALGORITMO");
            Console.WriteLine($"  Comparaciones:                       {quicksort.Comparaciones}");
            Console.WriteLine($"  Llamadas recursivas:                 {quicksort.LlamadasRecursivas}");
            Console.WriteLine($"  Llamadas totales (con la inicial):   {quicksort.LlamadasRecursivas + 1}");
            Console.WriteLine($"  Particiones realizadas:              {quicksort.Particiones}");
            Console.WriteLine($"  Intercambios:                        {quicksort.Intercambios}");
            Console.WriteLine($"  Profundidad máxima de recursión:     {quicksort.ProfundidadMaxima}");
            Console.WriteLine();
            Console.WriteLine($"  (Peor caso teórico para n = {n}: n(n-1)/2 = {n * (n - 1) / 2} comparaciones;");
            Console.WriteLine("   ocurre, por ejemplo, con una lista que ya viene ordenada.)");
        }

        // =============== FORMATO ===============

        static string Texto(int[] arreglo)
        {
            string texto = "";

            for (int i = 0; i < arreglo.Length; i++)
            {
                texto += arreglo[i].ToString().PadLeft(4);
            }

            return texto;
        }
    }
}
