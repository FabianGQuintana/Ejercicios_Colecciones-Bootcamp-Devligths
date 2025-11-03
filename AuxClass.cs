using System;
using System.Collections.Generic;
namespace Ejercicios_Colecciones
{
    internal class AuxClass
    {
        //Metodo para imprimir matriz de strings.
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

        // método para imprimir matrices de enteros.
        public void ImprimirTabla(string titulo, int[,] matriz)
        {
            int filas = matriz.GetLength(0);
            int cols = matriz.GetLength(1);

            // ancho de cada celda (4 es suficiente: " 35" o "-- ")
            int cellWidth = 4;

            // ancho total: borde izq "|| " + cols*cw + " ||"
            int totalWidth = 3 + cols * cellWidth + 3; // 3 = "|| ", 3 = " ||"

            // línea superior
            Console.WriteLine(new string('=', totalWidth));

            // título centrado según el ancho real
            string tituloCentrado = CentrarTexto($" {titulo} ", totalWidth);
            Console.WriteLine(tituloCentrado);

            // segunda línea
            Console.WriteLine(new string('=', totalWidth));

            // filas
            for (int i = 0; i < filas; i++)
            {
                Console.Write("|| ");
                for (int j = 0; j < cols; j++)
                {
                    string valor = matriz[i, j] == -1 ? "--" : matriz[i, j].ToString();
                    // alineamos a la derecha dentro del ancho de celda
                    Console.Write(valor.PadLeft(cellWidth));
                }
                Console.Write(" ||");
                Console.WriteLine();
            }

            Console.WriteLine(new string('=', totalWidth));
            Console.WriteLine();
        }

        // ayudante para centrar
        private string CentrarTexto(string texto, int anchoTotal)
        {
            if (texto.Length >= anchoTotal)
                return texto;

            int espacios = (anchoTotal - texto.Length) / 2;
            return new string(' ', espacios) + texto + new string(' ', anchoTotal - texto.Length - espacios);
        }
    }
}
