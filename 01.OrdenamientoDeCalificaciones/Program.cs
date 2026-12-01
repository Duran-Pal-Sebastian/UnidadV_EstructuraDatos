using System;
using System.Globalization;

namespace Programa1_Calificacion
{
    internal class Program
    {
        static Estudiante[] lista = new Estudiante[0];
        static Burbuja burbuja = new Burbuja();

        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("=== ORDENAMIENTO DE CALIFICACIONES (BURBUJA) ===");
                Console.WriteLine($"Estudiantes en la lista: {lista.Length}");
                Console.WriteLine();
                Console.WriteLine("1. Capturar nombres y calificaciones");
                Console.WriteLine("2. Generar calificaciones aleatorias");
                Console.WriteLine("3. Mostrar lista original");
                Console.WriteLine("4. Ordenar con Burbuja");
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
                        MostrarOriginal();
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

        static int LeerEnteroEnRango(string mensaje, int min, int max)
        {
            int valor = LeerEntero(mensaje);

            while (valor < min || valor > max)
            {
                valor = LeerEntero($"Debe estar entre {min} y {max}: ");
            }

            return valor;
        }

        static string LeerTexto(string mensaje)
        {
            string texto;

            do
            {
                Console.Write(mensaje);
                texto = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(texto));

            return texto.Trim();
        }

        static double LeerCalificacion(string mensaje)
        {
            double valor;
            Console.Write(mensaje);

            while (!double.TryParse(Console.ReadLine()?.Trim(), NumberStyles.AllowDecimalPoint,
                                    CultureInfo.InvariantCulture, out valor) ||
                   valor < 0 || valor > 100)
            {
                Console.Write("Calificación no válida (0 a 100, con punto decimal): ");
            }

            return valor;
        }

        // =============== OPCIONES ===============

        static void Capturar()
        {
            int cantidad = LeerEnteroEnRango("¿Cuántos estudiantes vas a capturar? (1-100): ", 1, 100);
            Estudiante[] nueva = new Estudiante[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine();
                string nombre = LeerTexto($"Estudiante {i + 1} - Nombre: ");
                double calificacion = LeerCalificacion("Calificación (0-100): ");

                nueva[i] = new Estudiante(nombre, calificacion);
            }

            lista = nueva;

            Console.WriteLine();
            Console.WriteLine($"Se capturaron {cantidad} estudiantes.");
            Pausa();
        }

        static void Generar()
        {
            int cantidad = LeerEnteroEnRango("¿Cuántas calificaciones generar? (1-100): ", 1, 100);
            Random azar = new Random();
            Estudiante[] nueva = new Estudiante[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                string nombre = "Estudiante " + (i + 1).ToString("00");
                double calificacion = azar.Next(0, 101);

                nueva[i] = new Estudiante(nombre, calificacion);
            }

            lista = nueva;

            Console.WriteLine($"Se generaron {cantidad} calificaciones aleatorias (0 a 100).");
            Pausa();
        }

        static void MostrarOriginal()
        {
            if (lista.Length == 0)
            {
                Console.WriteLine("No hay estudiantes. Captura o genera una lista primero.");
                Pausa();
                return;
            }

            Console.WriteLine("LISTA ORIGINAL");
            Console.WriteLine("No.".PadRight(5) + "Nombre".PadRight(24) + "Calificación");
            Console.WriteLine(new string('-', 42));

            for (int i = 0; i < lista.Length; i++)
            {
                Console.WriteLine((i + 1).ToString().PadRight(5) +
                                  Recortar(lista[i].Nombre).PadRight(24) +
                                  lista[i].CalificacionTexto);
            }

            Pausa();
        }

        static void Ordenar()
        {
            if (lista.Length == 0)
            {
                Console.WriteLine("No hay estudiantes. Captura o genera una lista primero.");
                Pausa();
                return;
            }

            Console.WriteLine("Orden:");
            Console.WriteLine("1. Menor a mayor (ascendente)");
            Console.WriteLine("2. Mayor a menor (descendente)");
            int orden = LeerEnteroEnRango("Opción: ", 1, 2);
            bool ascendente = orden == 1;

            Estudiante[] ordenada = burbuja.Ordenar(lista, ascendente);

            Console.WriteLine();
            Console.WriteLine("Orden aplicado: " + (ascendente ? "ASCENDENTE (menor a mayor)" : "DESCENDENTE (mayor a menor)"));
            Console.WriteLine();

            Console.WriteLine("No.".PadRight(5) + "LISTA ORIGINAL".PadRight(33) + "LISTA ORDENADA");
            Console.WriteLine(new string('-', 70));

            for (int i = 0; i < lista.Length; i++)
            {
                Console.WriteLine((i + 1).ToString().PadRight(5) +
                                  Fila(lista[i]).PadRight(33) +
                                  Fila(ordenada[i]));
            }

            MostrarConteos();
            MostrarEstadisticas(ordenada);

            Pausa();
        }

        static void MostrarConteos()
        {
            int n = lista.Length;

            Console.WriteLine();
            Console.WriteLine("CONTEO DEL ALGORITMO");
            Console.WriteLine($"  Elementos (n):          {n}");
            Console.WriteLine($"  Pasadas realizadas:     {burbuja.Pasadas}");
            Console.WriteLine($"  Comparaciones:          {burbuja.Comparaciones}");
            Console.WriteLine($"  Intercambios:           {burbuja.Intercambios}");
            Console.WriteLine($"  (Máximo teórico de comparaciones sin parada anticipada: n(n-1)/2 = {n * (n - 1) / 2})");
        }

        static void MostrarEstadisticas(Estudiante[] datos)
        {
            int n = datos.Length;
            double suma = 0;
            Estudiante mayor = datos[0];
            Estudiante menor = datos[0];

            for (int i = 0; i < n; i++)
            {
                suma += datos[i].Calificacion;

                if (datos[i].Calificacion > mayor.Calificacion)
                    mayor = datos[i];

                if (datos[i].Calificacion < menor.Calificacion)
                    menor = datos[i];
            }

            double mediana;
            if (n % 2 == 1)
                mediana = datos[n / 2].Calificacion;
            else
                mediana = (datos[n / 2 - 1].Calificacion + datos[n / 2].Calificacion) / 2;

            Console.WriteLine();
            Console.WriteLine("ESTADÍSTICAS");
            Console.WriteLine($"  Promedio:           {(suma / n).ToString("0.00", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"  Mediana:            {mediana.ToString("0.0", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"  Calificación mayor: {mayor.CalificacionTexto} ({mayor.Nombre})");
            Console.WriteLine($"  Calificación menor: {menor.CalificacionTexto} ({menor.Nombre})");
        }

        // =============== FORMATO ===============

        static string Recortar(string texto)
        {
            return texto.Length > 22 ? texto.Substring(0, 22) : texto;
        }

        static string Fila(Estudiante estudiante)
        {
            return Recortar(estudiante.Nombre).PadRight(24) + estudiante.CalificacionTexto.PadLeft(5);
        }
    }
}