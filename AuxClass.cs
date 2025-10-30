using System;
using System.Collections.Generic;
namespace Ejercicios_Colecciones
{
    internal class AuxClass
    {
        public void ImprimirTabla(string titulo, List<string> elementos)
        {
            Console.WriteLine(new string('=', 70));
            Console.WriteLine($"|| {titulo,-64}||");
            Console.WriteLine(new string('=', 70));

            if (elementos.Count == 0)
            {
                Console.WriteLine("|| (Sin elementos)".PadRight(68) + "||");
            }
            else
            {
                // Calcular la longitud máxima del texto
                int maxLen = 0;
                foreach (var e in elementos)
                    if (e.Length > maxLen) maxLen = e.Length;

                // Definir el ancho de columna total (por estética)
                int ancho = Math.Max(maxLen + 10, 60);

                foreach (string p in elementos)
                {
                    // Centramos el texto
                    int padding = (ancho - p.Length) / 2;
                    string linea = "||" + new string(' ', padding) + p + new string(' ', ancho - p.Length - padding) + "||";
                    Console.WriteLine(linea);
                }
            }
            Console.WriteLine(new string('=', 70));
            Console.WriteLine();
        }
    }
}
