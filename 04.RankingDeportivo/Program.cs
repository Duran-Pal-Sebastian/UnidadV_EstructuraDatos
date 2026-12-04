using System;
using System.Globalization;

namespace Programa4_RankingDeportivo
{
    internal class Program
    {
        const int MaxParticipantes = 50;
        const int MinimoParticipantes = 2;

        static Participante[] participantes = new Participante[MaxParticipantes];
        static int cantidad = 0;
        static Quicksort quicksort = new Quicksort();

        // Main
        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("=== RANKING DEPORTIVO (QUICKSORT) ===");
                Console.WriteLine($"Participantes registrados: {cantidad}");
                Console.WriteLine();
                Console.WriteLine("1. Registrar participante (nombre y puntuación)");
                Console.WriteLine("2. Cargar participantes de ejemplo (10)");
                Console.WriteLine("3. Mostrar participantes (orden de registro)");
                Console.WriteLine("4. Generar ranking con Quicksort (mayor a menor)");
                Console.WriteLine("5. Vaciar torneo");
                Console.WriteLine("0. Salir");

                opcion = LeerEntero("Seleccione una opción: ");
                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        Registrar();
                        break;
                    case 2:
                        CargarEjemplo();
                        break;
                    case 3:
                        MostrarParticipantes();
                        break;
                    case 4:
                        GenerarRanking();
                        break;
                    case 5:
                        Vaciar();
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

        // LeerTexto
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

        // LeerPuntuacion (solo dígitos y punto decimal, ej. 85 o 82.5)
        static double LeerPuntuacion(string mensaje)
        {
            double valor;
            Console.Write(mensaje);

            while (!double.TryParse(Console.ReadLine()?.Trim(), NumberStyles.AllowDecimalPoint,
                                    CultureInfo.InvariantCulture, out valor))
            {
                Console.Write("Puntuación no válida (número positivo, con punto decimal): ");
            }

            return valor;
        }

        // ExisteNombre
        static bool ExisteNombre(string nombre)
        {
            for (int i = 0; i < cantidad; i++)
            {
                if (string.Equals(participantes[i].Nombre, nombre, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        // Agregar
        static void Agregar(string nombre, double puntuacion)
        {
            participantes[cantidad] = new Participante(nombre, puntuacion);
            cantidad++;
        }

        // Registrar
        static void Registrar()
        {
            if (cantidad == MaxParticipantes)
            {
                Console.WriteLine($"El torneo está lleno ({MaxParticipantes} participantes).");
                Pausa();
                return;
            }

            string nombre = LeerTexto("Nombre del participante: ");

            if (ExisteNombre(nombre))
            {
                Console.WriteLine("Ya existe un participante con ese nombre.");
                Pausa();
                return;
            }

            double puntuacion = LeerPuntuacion("Puntuación: ");

            Agregar(nombre, puntuacion);

            Console.WriteLine($"Participante registrado ({cantidad} en total).");
            Pausa();
        }

        // CargarEjemplo
        static void CargarEjemplo()
        {
            if (cantidad > 0)
            {
                Console.WriteLine("Ya hay participantes. El ejemplo solo se carga con el torneo vacío (opción 5).");
                Pausa();
                return;
            }

            Agregar("Ana", 95);
            Agregar("Luis", 88);
            Agregar("Marta", 92);
            Agregar("Pedro", 75);
            Agregar("Sofía", 88);
            Agregar("Diego", 60);
            Agregar("Valeria", 99);
            Agregar("Carlos", 70);
            Agregar("Elena", 82.5);
            Agregar("Jorge", 55);

            Console.WriteLine("Se cargaron 10 participantes de ejemplo.");
            Pausa();
        }

        // MostrarParticipantes
        static void MostrarParticipantes()
        {
            if (cantidad == 0)
            {
                Console.WriteLine("No hay participantes registrados.");
                Pausa();
                return;
            }

            Console.WriteLine("PARTICIPANTES (orden de registro)");
            Console.WriteLine("No.".PadRight(5) + "Participante".PadRight(26) + "Puntos");
            Console.WriteLine(new string('-', 42));

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine((i + 1).ToString().PadRight(5) +
                                  Recortar(participantes[i].Nombre).PadRight(26) +
                                  participantes[i].PuntuacionTexto);
            }

            Pausa();
        }

        // GenerarRanking
        static void GenerarRanking()
        {
            if (cantidad < MinimoParticipantes)
            {
                Console.WriteLine($"Se necesitan al menos {MinimoParticipantes} participantes para generar el ranking (hay {cantidad}).");
                Pausa();
                return;
            }

            Participante[] ranking = quicksort.Ordenar(participantes, cantidad);

            Console.WriteLine("RANKING DEL TORNEO (mayor a menor puntuación)");
            Console.WriteLine();
            Console.WriteLine("Pos.".PadRight(7) + "Participante".PadRight(26) + "Puntos".PadRight(10) + "Nota");
            Console.WriteLine(new string('-', 56));

            int posicion = 1;

            for (int i = 0; i < cantidad; i++)
            {
                if (i > 0 && ranking[i].Puntuacion != ranking[i - 1].Puntuacion)
                    posicion = i + 1;

                bool empate = (i > 0 && ranking[i].Puntuacion == ranking[i - 1].Puntuacion) ||
                              (i < cantidad - 1 && ranking[i].Puntuacion == ranking[i + 1].Puntuacion);

                Console.WriteLine(posicion.ToString().PadRight(7) +
                                  Recortar(ranking[i].Nombre).PadRight(26) +
                                  ranking[i].PuntuacionTexto.PadRight(10) +
                                  (empate ? "empate" : ""));
            }

            Console.WriteLine();
            Console.WriteLine("Los participantes con la misma puntuación comparten posición.");
            Console.WriteLine();
            Console.WriteLine("CONTEO DEL ALGORITMO");
            Console.WriteLine($"  Participantes ordenados: {cantidad}");
            Console.WriteLine($"  Comparaciones:           {quicksort.Comparaciones}");
            Console.WriteLine($"  Intercambios:            {quicksort.Intercambios}");

            Pausa();
        }

        // Vaciar
        static void Vaciar()
        {
            if (cantidad == 0)
            {
                Console.WriteLine("El torneo ya está vacío.");
                Pausa();
                return;
            }

            Console.Write($"¿Seguro que quieres borrar {cantidad} participante(s)? (s/n): ");
            string respuesta = Console.ReadLine();

            if (respuesta != null && respuesta.Trim().ToLower() == "s")
            {
                participantes = new Participante[MaxParticipantes];
                cantidad = 0;
                Console.WriteLine("Torneo vaciado.");
            }
            else
            {
                Console.WriteLine("No se borró nada.");
            }

            Pausa();
        }

        // Recortar
        static string Recortar(string texto)
        {
            return texto.Length > 24 ? texto.Substring(0, 24) : texto;
        }
    }
}
