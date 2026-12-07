using System;
using System.Globalization;

namespace Programa7_RadixSort
{
    internal class Program
    {
        static int[] numeros = null;
        static RadixSort radix = new RadixSort();

        // Main
        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("=== NÚMEROS DE IDENTIFICACIÓN (RADIX SORT) ===");
                Console.WriteLine($"Números cargados: {(numeros != null ? numeros.Length.ToString() : "ninguno")}");
                Console.WriteLine();
                Console.WriteLine("1. Capturar números no negativos");
                Console.WriteLine("2. Generar números aleatorios");
                Console.WriteLine("3. Mostrar lista actual");
                Console.WriteLine("4. Ordenar con Radix Sort");
                Console.WriteLine("0. Salir");

                opcion = LeerEntero("Seleccione una opción: ");
                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        Capturar();
                        break;
                    case 2:
                        Generar();
                        break;
                    case 3:
                        MostrarActual();
                        break;
                    case 4:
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

        // Pausa
        static void Pausa()
        {
            Console.WriteLine();
            Console.WriteLine("Presiona una tecla para continuar...");
            Console.ReadKey();
        }

        // LeerEntero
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

        // LeerEnteroEnRango
        static int LeerEnteroEnRango(string mensaje, int min, int max)
        {
            int valor = LeerEntero(mensaje);

            while (valor < min || valor > max)
            {
                valor = LeerEntero($"Debe estar entre {min} y {max}: ");
            }

            return valor;
        }

        // LeerNoNegativo (solo dígitos: no acepta signo ni decimales)
        static int LeerNoNegativo(string mensaje)
        {
            int valor;
            Console.Write(mensaje);

            while (!int.TryParse(Console.ReadLine()?.Trim(), NumberStyles.None,
                                 CultureInfo.InvariantCulture, out valor))
            {
                Console.Write("Número no válido (entero no negativo, hasta 2147483647): ");
            }

            return valor;
        }

        // Capturar
        static void Capturar()
        {
            int cantidad = LeerEnteroEnRango("¿Cuántos números vas a capturar? (2-100): ", 2, 100);
            int[] nueva = new int[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                nueva[i] = LeerNoNegativo($"Número {i + 1} de {cantidad}: ");
            }

            numeros = nueva;

            Console.WriteLine();
            Console.WriteLine("Lista capturada.");
            Pausa();
        }

        // Generar
        static void Generar()
        {
            int cantidad = LeerEnteroEnRango("¿Cuántos números generar? (2-100): ", 2, 100);
            Random azar = new Random();
            int[] nueva = new int[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                nueva[i] = azar.Next(0, 100000);
            }

            numeros = nueva;

            Console.WriteLine($"Se generaron {cantidad} números aleatorios (0 a 99999):");
            Console.WriteLine();
            MostrarLista(numeros);
            Pausa();
        }

        // MostrarActual
        static void MostrarActual()
        {
            if (numeros == null)
            {
                Console.WriteLine("No hay lista. Captura o genera una primero.");
                Pausa();
                return;
            }

            Console.WriteLine("LISTA ACTUAL");
            MostrarLista(numeros);
            Pausa();
        }

        // Ordenar
        static void Ordenar()
        {
            if (numeros == null)
            {
                Console.WriteLine("No hay lista. Captura o genera una primero.");
                Pausa();
                return;
            }

            Console.Write("¿Mostrar el paso a paso con las cubetas? (s/n): ");
            string respuesta = Console.ReadLine();
            bool mostrarPasos = respuesta != null && respuesta.Trim().ToLower() == "s";

            int[] ordenados = radix.Ordenar(numeros);

            Console.WriteLine();
            Console.WriteLine("ANTES DEL ORDENAMIENTO");
            MostrarLista(numeros);

            if (mostrarPasos)
            {
                MostrarPasos();
            }

            Console.WriteLine();
            Console.WriteLine("DESPUÉS DEL ORDENAMIENTO (Radix Sort, ascendente)");
            MostrarLista(ordenados);

            MostrarConteos();
            Pausa();
        }

        // MostrarPasos
        static void MostrarPasos()
        {
            for (int k = 0; k < radix.Pasos.Count; k++)
            {
                PasoRadix paso = radix.Pasos[k];

                Console.WriteLine();
                Console.WriteLine(new string('-', 70));
                Console.WriteLine($"PASADA {k + 1}: {paso.Posicion.ToUpper()}  " +
                                  $"(dígito = (número / {paso.Divisor}) % 10)");
                Console.WriteLine(new string('-', 70));
                Console.WriteLine("Distribución en cubetas:");

                for (int d = 0; d < 10; d++)
                {
                    string contenido = paso.Cubetas[d].Length == 0
                        ? "-"
                        : string.Join("  ", paso.Cubetas[d]);

                    Console.WriteLine($"  Cubeta {d}: {contenido}");
                }

                Console.WriteLine("Lista después de recoger las cubetas:");
                MostrarLista(paso.Resultado);
            }
        }

        // MostrarConteos
        static void MostrarConteos()
        {
            Console.WriteLine();
            Console.WriteLine("CONTEO DEL ALGORITMO");
            Console.WriteLine($"  Pasadas (dígitos del mayor):                   {radix.Pasadas}");
            Console.WriteLine($"  Distribuciones en cubetas (n x pasadas):       {radix.Distribuciones}");
            Console.WriteLine("  Comparaciones entre claves al distribuir:      0");
            Console.WriteLine($"  Comparaciones solo para hallar el mayor:       {radix.ComparacionesParaMayor}");
            Console.WriteLine();
            Console.WriteLine("Radix Sort no compara los números entre sí para ordenarlos: los reparte");
            Console.WriteLine("según sus dígitos (unidades, decenas, centenas...).");
        }

        // MostrarLista (10 números por renglón)
        static void MostrarLista(int[] datos)
        {
            int ancho = 4;

            for (int i = 0; i < datos.Length; i++)
            {
                int largo = datos[i].ToString().Length + 2;
                if (largo > ancho)
                    ancho = largo;
            }

            for (int i = 0; i < datos.Length; i++)
            {
                Console.Write(datos[i].ToString().PadLeft(ancho));

                if ((i + 1) % 10 == 0 || i == datos.Length - 1)
                    Console.WriteLine();
            }
        }
    }
}