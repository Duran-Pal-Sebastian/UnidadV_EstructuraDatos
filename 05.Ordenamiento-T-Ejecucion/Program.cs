using System;
using System.Globalization;

namespace Programa5_ShellSort
{
    internal class Program
    {
        static double[] tiempos = null;
        static ShellSort shell = new ShellSort();
        static ShellSort insercion = new ShellSort();

        // Main
        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("=== TIEMPOS DE EJECUCIÓN (SHELLSORT) ===");
                Console.WriteLine($"Mediciones cargadas: {(tiempos != null ? tiempos.Length.ToString() : "ninguna")}");
                Console.WriteLine();
                Console.WriteLine("1. Capturar tiempos de ejecución (ms)");
                Console.WriteLine("2. Generar tiempos aleatorios");
                Console.WriteLine("3. Mostrar lista actual");
                Console.WriteLine("4. Ordenar con ShellSort");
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

        // LeerTiempo (milisegundos, mayor a 0, con punto decimal)
        static double LeerTiempo(string mensaje)
        {
            double valor;
            Console.Write(mensaje);

            while (!double.TryParse(Console.ReadLine()?.Trim(), NumberStyles.AllowDecimalPoint,
                                    CultureInfo.InvariantCulture, out valor) || valor <= 0)
            {
                Console.Write("Tiempo no válido (mayor a 0, con punto decimal): ");
            }

            return valor;
        }

        // Capturar
        static void Capturar()
        {
            int cantidad = LeerEnteroEnRango("¿Cuántas mediciones vas a capturar? (2-100): ", 2, 100);
            double[] nueva = new double[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                nueva[i] = LeerTiempo($"Tiempo {i + 1} de {cantidad} (ms): ");
            }

            tiempos = nueva;

            Console.WriteLine();
            Console.WriteLine("Mediciones capturadas.");
            Pausa();
        }

        // Generar
        static void Generar()
        {
            int cantidad = LeerEnteroEnRango("¿Cuántas mediciones generar? (2-100): ", 2, 100);
            Random azar = new Random();
            double[] nueva = new double[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                nueva[i] = Math.Round(1 + azar.NextDouble() * 499, 1);
            }

            tiempos = nueva;

            Console.WriteLine($"Se generaron {cantidad} tiempos aleatorios (1 a 500 ms):");
            Console.WriteLine();
            MostrarLista(tiempos);
            Pausa();
        }

        // MostrarActual
        static void MostrarActual()
        {
            if (tiempos == null)
            {
                Console.WriteLine("No hay mediciones. Captura o genera una lista primero.");
                Pausa();
                return;
            }

            Console.WriteLine("LISTA ACTUAL (ms)");
            MostrarLista(tiempos);
            Pausa();
        }

        // Ordenar
        static void Ordenar()
        {
            if (tiempos == null)
            {
                Console.WriteLine("No hay mediciones. Captura o genera una lista primero.");
                Pausa();
                return;
            }

            int n = tiempos.Length;

            Console.WriteLine("Secuencia de intervalos:");
            Console.WriteLine("1. Shell (n/2, n/4, ... , 1)");
            Console.WriteLine("2. Knuth (..., 40, 13, 4, 1)");
            int tipo = LeerEnteroEnRango("Opción: ", 1, 2);

            Console.Write("¿Mostrar la lista después de cada intervalo? (s/n): ");
            string respuesta = Console.ReadLine();
            bool mostrarPasos = respuesta != null && respuesta.Trim().ToLower() == "s";

            int[] intervalos = tipo == 1 ? ShellSort.IntervalosShell(n) : ShellSort.IntervalosKnuth(n);

            double[] ordenados = shell.Ordenar(tiempos, intervalos);
            insercion.Ordenar(tiempos, new int[] { 1 });

            Console.WriteLine();
            Console.WriteLine("Intervalos utilizados: " + string.Join(", ", intervalos));
            Console.WriteLine();
            Console.WriteLine("LISTA ORIGINAL (ms)");
            MostrarLista(tiempos);

            if (mostrarPasos)
            {
                Console.WriteLine();
                Console.WriteLine("PASO A PASO");

                foreach (PasoIntervalo paso in shell.Pasos)
                {
                    Console.WriteLine($"Después del intervalo {paso.Intervalo} " +
                                      $"({paso.Comparaciones} comparaciones, {paso.Movimientos} movimientos):");
                    MostrarLista(paso.Estado);
                }
            }

            Console.WriteLine();
            Console.WriteLine("LISTA ORDENADA (ms, menor a mayor)");
            MostrarLista(ordenados);

            MostrarConteos();
            Pausa();
        }

        // MostrarConteos
        static void MostrarConteos()
        {
            Console.WriteLine();
            Console.WriteLine("CONTEO POR INTERVALO");
            Console.WriteLine("Intervalo".PadRight(12) + "Comparaciones".PadRight(16) + "Movimientos");
            Console.WriteLine(new string('-', 40));

            foreach (PasoIntervalo paso in shell.Pasos)
            {
                Console.WriteLine(paso.Intervalo.ToString().PadRight(12) +
                                  paso.Comparaciones.ToString().PadRight(16) +
                                  paso.Movimientos);
            }

            Console.WriteLine(new string('-', 40));
            Console.WriteLine("Total".PadRight(12) +
                              shell.Comparaciones.ToString().PadRight(16) +
                              shell.Movimientos);

            Console.WriteLine();
            Console.WriteLine("COMPARACIÓN CON INSERCIÓN SIMPLE (un solo intervalo = 1)");
            Console.WriteLine("".PadRight(16) + "ShellSort".PadRight(14) + "Inserción simple");
            Console.WriteLine("Comparaciones".PadRight(16) + shell.Comparaciones.ToString().PadRight(14) + insercion.Comparaciones);
            Console.WriteLine("Movimientos".PadRight(16) + shell.Movimientos.ToString().PadRight(14) + insercion.Movimientos);
            Console.WriteLine();
            Console.WriteLine("ShellSort hizo " + Diferencia(shell.Comparaciones, insercion.Comparaciones) + " comparaciones y " +
                              Diferencia(shell.Movimientos, insercion.Movimientos) + " movimientos que la inserción simple.");

            if (tiempos.Length < 30)
            {
                Console.WriteLine("Con pocas mediciones la diferencia es pequeña: prueba con 100 para ver la mejora.");
            }
        }

        // Diferencia
        static string Diferencia(int conShell, int conInsercion)
        {
            if (conInsercion == 0)
                return "lo mismo de";

            double porcentaje = (conInsercion - conShell) * 100.0 / conInsercion;

            if (porcentaje >= 0)
                return porcentaje.ToString("0.0", CultureInfo.InvariantCulture) + "% menos";

            return (-porcentaje).ToString("0.0", CultureInfo.InvariantCulture) + "% más";
        }

        // MostrarLista (10 valores por renglón)
        static void MostrarLista(double[] datos)
        {
            for (int i = 0; i < datos.Length; i++)
            {
                Console.Write(Texto(datos[i]).PadLeft(9));

                if ((i + 1) % 10 == 0 || i == datos.Length - 1)
                    Console.WriteLine();
            }
        }

        // Texto
        static string Texto(double valor)
        {
            return valor.ToString("0.##", CultureInfo.InvariantCulture);
        }
    }
}