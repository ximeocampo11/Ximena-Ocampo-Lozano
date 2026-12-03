using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Lista de frutas");
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine("---------------------------------------------");

        List<string> frutas = new List<string>();
        List<string> sabores = new List<string>();

        frutas.Add("Manzana");
        sabores.Add("dulce");

        frutas.Add("Banano");
        sabores.Add("dulce");

        frutas.Add("Fresa");
        sabores.Add("dulce");

        frutas.Add("Mango");
        sabores.Add("dulce");

        frutas.Add("Pina");
        sabores.Add("acida");

        frutas.Add("Uva");
        sabores.Add("dulce");

        frutas.Add("Naranja");
        sabores.Add("citrica");

        frutas.Add("Sandia");
        sabores.Add("refrescante");

        frutas.Add("Papaya");
        sabores.Add("dulce");

        frutas.Add("Kiwi");
        sabores.Add("acida");

        frutas.Insert(0, "Mora");
        sabores.Insert(0, "acida");

        frutas.Insert(1, "Mandarina");
        sabores.Insert(1, "citrica");

        Console.ResetColor();

        string continuar = "s";

        while (continuar.ToLower() == "s")
        {
            Console.WriteLine();
            for (int i = 0; i < frutas.Count; i++)
            {
                Console.WriteLine("| " + (i + 1) + " | " + frutas[i]);
            }

            Console.WriteLine();
            Console.Write("Escoge el numero de una fruta: ");
            string entrada = Console.ReadLine() ?? "";
            int opcion;

            if (int.TryParse(entrada, out opcion) && opcion >= 1 && opcion <= frutas.Count)
            {
                int indice = opcion - 1;
                Console.WriteLine("Fruta: " + frutas[indice] + " | Sabor: " + sabores[indice]);
            }
            else
            {
                Console.WriteLine("Numero no valido.");
            }

            Console.Write("Deseas escoger otra fruta? (s/n): ");
            continuar = Console.ReadLine() ?? "n";
        }
    }
}