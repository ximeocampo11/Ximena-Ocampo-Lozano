using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        const int numEstudiantes = 5;
        const int numCortes = 3;
        double[,] calificaciones = new double[numEstudiantes, numCortes];
        double[] promediosEstudiantes = new double[numEstudiantes];

        // 1 y 2. Solicitar y validar las calificaciones por teclado (entre 0 y 5)
        Console.WriteLine("=== INGRESO DE CALIFICACIONES ===");
        for (int i = 0; i < numEstudiantes; i++)
        {
            Console.WriteLine($"\nEstudiante {i + 1}:");
            for (int j = 0; j < numCortes; j++)
            {
                double nota;
                bool esValida;
                do
                {
                    Console.Write($"  Ingrese la nota del Corte {j + 1} (0.0 - 5.0): ");
                    // Se reemplaza ',' por '.' para evitar errores según la configuración regional
                    string entrada = Console.ReadLine()?.Replace(',', '.') ?? "";
                    esValida = double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out nota)
                               && nota >= 0.0 && nota <= 5.0;

                    if (!esValida)
                    {
                        Console.WriteLine("  [Error] Ingrese un número válido entre 0 y 5.");
                    }
                } while (!esValida);

                calificaciones[i, j] = nota;
            }
        }

        // 3 y 4. Mostrar matriz completa y calcular promedio de cada estudiante
        Console.WriteLine("\n=== TABLA DE CALIFICACIONES Y PROMEDIOS ===");
        Console.WriteLine("Estudiante\tCorte 1\t\tCorte 2\t\tCorte 3\t\tPromedio");
        Console.WriteLine("-------------------------------------------------------------------------");

        double sumaGeneral = 0;
        int aprobados = 0;
        int reprobados = 0;
        double mejorPromedio = -1;
        int mejorEstudiante = 0;

        for (int i = 0; i < numEstudiantes; i++)
        {
            double sumaEstudiante = 0;
            Console.Write($"Estudiante {i + 1}\t");

            for (int j = 0; j < numCortes; j++)
            {
                Console.Write($"{calificaciones[i, j]:F1}\t\t");
                sumaEstudiante += calificaciones[i, j];
            }

            double promedio = sumaEstudiante / numCortes;
            promediosEstudiantes[i] = promedio;
            sumaGeneral += promedio;

            Console.WriteLine($"{promedio:F2}");

            // 5. Identificar al estudiante con el promedio más alto
            if (promedio > mejorPromedio)
            {
                mejorPromedio = promedio;
                mejorEstudiante = i + 1;
            }

            // 7. Contabilizar aprobados y reprobados (nota >= 3.0)
            if (promedio >= 3.0)
            {
                aprobados++;
            }
            else
            {
                reprobados++;
            }
        }

        // 6. Calcular el promedio general del grupo
        double promedioGeneral = sumaGeneral / numEstudiantes;

        // 8. Calcular el promedio de cada corte académico
        Console.WriteLine("\n=== PROMEDIO POR CORTE ACADÉMICO ===");
        for (int j = 0; j < numCortes; j++)
        {
            double sumaCorte = 0;
            for (int i = 0; i < numEstudiantes; i++)
            {
                sumaCorte += calificaciones[i, j];
            }
            double promedioCorte = sumaCorte / numEstudiantes;
            Console.WriteLine($"Promedio Corte {j + 1}: {promedioCorte:F2}");
        }

        // Resumen final de resultados
        Console.WriteLine("\n=== RESUMEN GENERAL ===");
        Console.WriteLine($"Promedio general del grupo: {promedioGeneral:F2}");
        Console.WriteLine($"Mejor promedio: Estudiante {mejorEstudiante} ({mejorPromedio:F2})");
        Console.WriteLine($"Estudiantes aprobados: {aprobados}");
        Console.WriteLine($"Estudiantes reprobados: {reprobados}");
    }
}
