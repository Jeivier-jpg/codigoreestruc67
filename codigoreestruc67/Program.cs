using System;
using System.Collections.Generic;

namespace Act1_Uni2
{
    internal class Program
    {
        static void Main()
        {
            int cantidad = PedirCantidadPersonas(); // FUNCIÓN 1

            List<string> nombres = new List<string>();
            List<int> edades = new List<int>();

            RegistrarPersonas(cantidad, nombres, edades); // PROCEDIMIENTO

            MostrarResultados(cantidad, nombres, edades); // FUNCIÓN 2

            Console.WriteLine("\nPrograma finalizado.");
            Console.ReadKey();
        }

        // -------- FUNCIÓN 1 --------
        // Retorna un entero
        static int PedirCantidadPersonas()
        {
            int cantidad;

            while (true)
            {
                Console.Write("Ingrese la cantidad de personas (mínimo 1): ");
                string? entrada = Console.ReadLine();

                if (int.TryParse(entrada, out cantidad) && cantidad >= 1)
                    return cantidad;

                Console.WriteLine("⚠ Error: Debe ingresar un número entero mayor o igual a 1.\n");
            }
        }

        // -------- PROCEDIMIENTO --------
        // No retorna nada (void)
        static void RegistrarPersonas(int cantidad, List<string> nombres, List<int> edades)
        {
            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\nPersona #{i + 1}");

                string nombre;
                while (true)
                {
                    Console.Write("Nombre: ");
                    nombre = Console.ReadLine() ?? "";

                    if (!string.IsNullOrWhiteSpace(nombre))
                        break;

                    Console.WriteLine("⚠ Error: El nombre no puede estar vacío.");
                }

                nombres.Add(nombre);

                int edad;
                while (true)
                {
                    Console.Write("Edad: ");
                    string? entradaEdad = Console.ReadLine();

                    if (int.TryParse(entradaEdad, out edad) && edad >= 0)
                        break;

                    Console.WriteLine("⚠ Error: Ingrese una edad válida (número entero positivo).");
                }

                edades.Add(edad);
            }
        }

        // -------- FUNCIÓN 2 --------
        // Retorna string
        static string MostrarResultados(int cantidad, List<string> nombres, List<int> edades)
        {
            Console.WriteLine("\n--- LISTA GENERAL ---");

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"{nombres[i]} - {edades[i]} años");
            }

            if (cantidad == 1)
            {
                string resultado = edades[0] >= 18
                    ? "Es mayor de edad."
                    : "Es menor de edad.";

                Console.WriteLine(resultado);
                return resultado;
            }
            else
            {
                List<string> mayores = new List<string>();
                List<string> menores = new List<string>();

                for (int i = 0; i < cantidad; i++)
                {
                    if (edades[i] >= 18)
                        mayores.Add($"{nombres[i]} - {edades[i]} años");
                    else
                        menores.Add($"{nombres[i]} - {edades[i]} años");
                }

                if (mayores.Count > 0)
                {
                    Console.WriteLine("\n--- MAYORES DE EDAD ---");
                    foreach (var persona in mayores)
                        Console.WriteLine(persona);
                }

                if (menores.Count > 0)
                {
                    Console.WriteLine("\n--- MENORES DE EDAD ---");
                    foreach (var persona in menores)
                        Console.WriteLine(persona);
                }

                return "Resultados mostrados correctamente.";
            }
        }
    }
}
