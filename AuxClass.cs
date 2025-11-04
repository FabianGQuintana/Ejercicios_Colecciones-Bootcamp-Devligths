using System;
using System.Collections.Generic;

namespace Ejercicios_Colecciones
{
    internal class AuxClass
    {
        // =============================================================
        // MÉTODO PARA IMPRIMIR LISTAS DE STRINGS
        // =============================================================
        public void ImprimirTabla(string titulo, List<string> listaDeTextos)
        {
            Console.WriteLine(new string('=', 70));
            Console.WriteLine($"|| {titulo,-64}||");
            Console.WriteLine(new string('=', 70));

            if (listaDeTextos.Count == 0)
            {
                Console.WriteLine("|| (Sin elementos)".PadRight(68) + "||");
            }
            else
            {
                // Calcular la longitud máxima del texto
                int longitudMaxima = 0;
                foreach (var texto in listaDeTextos)
                    if (texto.Length > longitudMaxima)
                        longitudMaxima = texto.Length;

                // Definir el ancho total por estética
                int anchoTabla = Math.Max(longitudMaxima + 10, 60);

                // Imprimir cada elemento centrado
                foreach (string texto in listaDeTextos)
                {
                    int espaciosLaterales = (anchoTabla - texto.Length) / 2;
                    string linea = "||" + new string(' ', espaciosLaterales) + texto +
                                   new string(' ', anchoTabla - texto.Length - espaciosLaterales) + "||";
                    Console.WriteLine(linea);
                }
            }

            Console.WriteLine(new string('=', 70));
            Console.WriteLine();
        }

        // =============================================================
        // MÉTODO PARA IMPRIMIR MATRICES DE ENTEROS
        // =============================================================
        public void ImprimirTabla(string titulo, int[,] matrizEnteros)
        {
            int cantidadFilas = matrizEnteros.GetLength(0);
            int cantidadColumnas = matrizEnteros.GetLength(1);

            int anchoCelda = 4; // ancho de cada número
            int anchoTotal = 3 + cantidadColumnas * anchoCelda + 3;

            Console.WriteLine(new string('=', anchoTotal));
            string tituloCentrado = CentrarTexto($" {titulo} ", anchoTotal);
            Console.WriteLine(tituloCentrado);
            Console.WriteLine(new string('=', anchoTotal));

            for (int fila = 0; fila < cantidadFilas; fila++)
            {
                Console.Write("|| ");
                for (int columna = 0; columna < cantidadColumnas; columna++)
                {
                    string valorCelda = matrizEnteros[fila, columna] == -1 ? "--" : matrizEnteros[fila, columna].ToString();
                    Console.Write(valorCelda.PadLeft(anchoCelda));
                }
                Console.Write(" ||");
                Console.WriteLine();
            }

            Console.WriteLine(new string('=', anchoTotal));
            Console.WriteLine();
        }

        // =============================================================
        // MÉTODO PARA IMPRIMIR MATRICES DE CARACTERES
        // =============================================================
        public void ImprimirTabla(string titulo, char[,] matrizCaracteres)
        {
            int cantidadFilas = matrizCaracteres.GetLength(0);
            int cantidadColumnas = matrizCaracteres.GetLength(1);

            int anchoCelda = 3; // espacio por carácter
            int anchoTotal = 3 + cantidadColumnas * anchoCelda + 3;

            Console.WriteLine(new string('=', anchoTotal));
            string tituloCentrado = CentrarTexto($" {titulo} ", anchoTotal);
            Console.WriteLine(tituloCentrado);
            Console.WriteLine(new string('=', anchoTotal));

            for (int fila = 0; fila < cantidadFilas; fila++)
            {
                Console.Write("|| ");
                for (int columna = 0; columna < cantidadColumnas; columna++)
                {
                    char caracter = matrizCaracteres[fila, columna] == '\0' ? ' ' : matrizCaracteres[fila, columna];
                    Console.Write(caracter.ToString().PadLeft(anchoCelda));
                }
                Console.Write(" ||");
                Console.WriteLine();
            }

            Console.WriteLine(new string('=', anchoTotal));
            Console.WriteLine();
        }


        // =============================================================
        // MÉTODO AUXILIAR PARA CENTRAR TEXTO
        // =============================================================
        private string CentrarTexto(string texto, int anchoTotal)
        {
            if (texto.Length >= anchoTotal)
                return texto;

            int espaciosIzquierda = (anchoTotal - texto.Length) / 2;
            return new string(' ', espaciosIzquierda) +
                   texto +
                   new string(' ', anchoTotal - texto.Length - espaciosIzquierda);
        }
    }
}
