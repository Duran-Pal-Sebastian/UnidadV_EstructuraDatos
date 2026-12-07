using System;
using System.Globalization;

namespace Programa6_Matriculas
{
    internal class Program
    {
        const int Minimo = 15;
        const int Maximo = 100;

        // Main
        static void Main()
        {
            int procesadas = 0;
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("=== ORGANIZACIÓN DE MATRÍCULAS (SHELLSORT) ===");
                Console.WriteLine($"Secuencias procesadas: {procesadas}");
                Console.WriteLine();
                Console.WriteLine($"1. Capturar matrículas (mínimo {Minimo})");
                Console.WriteLine("2. Generar matrículas aleatorias");
                Console.WriteLine("0. Salir");

                opcion = LeerEntero("Seleccione una opción: ");
                Console.WriteLine();

                long[] matriculas = null;

                switch (opcion)
                {
                    case 1:
                        matriculas = Capturar();
                        break;
                    case 2:
                        matriculas = Generar();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        Pausa();
                        break;
                }

                if (matriculas != null)
                {
                    Procesar(matriculas);
                    procesadas++;

                    if (!PreguntarSiNo("¿Procesar otra secuencia de matrículas? (s/n): "))
                    {
                        Console.WriteLine("Saliendo...");
                        opcion = 0;
                    }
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

        // LeerMatricula (solo dígitos, mayor a 0, máximo 12 dígitos)
        static long LeerMatricula(string mensaje)
        {
            long valor;
            Console.Write(mensaje);

            while (!long.TryParse(Console.ReadLine()?.Trim(), NumberStyles.None,
                                  CultureInfo.InvariantCulture, out valor) ||
                   valor <= 0 || valor > 999999999999)
            {
                Console.Write("Matrícula no válida (solo dígitos, mayor a 0, máximo 12 dígitos): ");
            }

            return valor;
        }

        // PreguntarSiNo
        static bool PreguntarSiNo(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string respuesta = Console.ReadLine()?.Trim().ToLower();

                if (respuesta == "s" || respuesta == "si" || respuesta == "sí")
                    return true;

                if (respuesta == "n" || respuesta == "no")
                    return false;

                Console.WriteLine("Responde s o n.");
            }
        }

        // Existe
        static bool Existe(long[] datos, int cantidad, long valor)
        {
            for (int i = 0; i < cantidad; i++)
            {
                if (datos[i] == valor)
                    return true;
            }

            return false;
        }

        // Capturar
        static long[] Capturar()
        {
            int cantidad = LeerEnteroEnRango($"¿Cuántas matrículas vas a capturar? ({Minimo}-{Maximo}): ", Minimo, Maximo);
            long[] matriculas = new long[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                long valor = LeerMatricula($"Matrícula {i + 1} de {cantidad}: ");

                while (Existe(matriculas, i, valor))
                {
                    valor = LeerMatricula("Esa matrícula ya fue capturada. Ingresa otra: ");
                }

                matriculas[i] = valor;
            }

            return matriculas;
        }

        // Generar
        static long[] Generar()
        {
            int cantidad = LeerEnteroEnRango($"¿Cuántas matrículas generar? ({Minimo}-{Maximo}): ", Minimo, Maximo);
            Random azar = new Random();
            long[] matriculas = new long[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                long valor;

                do
                {
                    valor = azar.Next(20000000, 26000000);
                } while (Existe(matriculas, i, valor));

                matriculas[i] = valor;
            }

            return matriculas;
        }

        // Procesar
        static void Procesar(long[] matriculas)
        {
            ShellSort shell = new ShellSort();
            long[] ordenadas = shell.Ordenar(matriculas);

            Console.WriteLine();
            Console.WriteLine("Intervalos utilizados: " + string.Join(", ", shell.Intervalos));
            Console.WriteLine();
            Console.WriteLine("No.".PadRight(6) + "ORIGINAL".PadRight(16) + "ORDENADA (ascendente)");
            Console.WriteLine(new string('-', 44));

            for (int i = 0; i < matriculas.Length; i++)
            {
                Console.WriteLine((i + 1).ToString().PadRight(6) +
                                  matriculas[i].ToString().PadRight(16) +
                                  ordenadas[i]);
            }

            Console.WriteLine();
            Console.WriteLine($"Matrículas ordenadas: {matriculas.Length}");
            Console.WriteLine($"Comparaciones: {shell.Comparaciones} | Movimientos: {shell.Movimientos}");
            Console.WriteLine();
        }
    }
}