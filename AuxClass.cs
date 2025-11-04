using System;
using System.Collections.Generic;

namespace Ejercicios_Colecciones
{
    internal class AuxClass
    {

        #region Metodos de salida para imprimir listas/matrices.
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

        #endregion

        //=======================================================================================================0
        //Metodos para el ejercicio 11. EXTRA
        //=======================================================================================================0
        #region EXTRA-Ejercicio 11

        // --- COLECCIONES PRINCIPALES ---
        private List<string> productos = new List<string>();
        private Dictionary<string, int> stock = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private Stack<string> historial = new Stack<string>();

        // ------------------------------------------------------------
        // i. Agregar un producto y su cantidad
        // ------------------------------------------------------------
        public void AgregarProducto()
        {
            string nombre = LeerTexto("Ingrese el nombre del producto: ");

            int cantidad = LeerEnteroNoNegativo($"Ingrese la cantidad inicial de \"{nombre}\": ");

            if (!ContieneProducto(nombre))
                productos.Add(nombre);

            if (stock.ContainsKey(nombre))
                stock[nombre] += cantidad;
            else
                stock[nombre] = cantidad;

            historial.Push($"[+] Agregado: {nombre} (+{cantidad}) - {DateTime.Now:HH:mm:ss}");
            Console.WriteLine($"Se agregó/actualizó \"{nombre}\". Stock actual: {stock[nombre]}.\n");
        }

        // ------------------------------------------------------------
        // ii. Vender un producto (restando stock)
        // ------------------------------------------------------------
        public void VenderProducto()
        {
            if (productos.Count == 0)
            {
                Console.WriteLine("No hay productos en el inventario.\n");
                return;
            }

            string nombre = LeerTexto("Producto a vender: ");

            if (!stock.ContainsKey(nombre))
            {
                Console.WriteLine($"El producto \"{nombre}\" no existe.\n");
                return;
            }

            int disponible = stock[nombre];
            if (disponible == 0)
            {
                Console.WriteLine($"No hay stock disponible de \"{nombre}\".\n");
                return;
            }

            int cantidad = LeerEnteroEnRango($"Cantidad a vender (disponible: {disponible}): ", 1, disponible);
            stock[nombre] -= cantidad;

            historial.Push($"[-] Vendido: {nombre} (-{cantidad}) - {DateTime.Now:HH:mm:ss}"); //Manejo de horario 
            Console.WriteLine($"Venta registrada. Stock restante de \"{nombre}\": {stock[nombre]}.\n");
        }

        // ------------------------------------------------------------
        // iii. Mostrar inventario actual
        // ------------------------------------------------------------
        public void MostrarInventario()
        {
            if (productos.Count == 0)
            {
                Console.WriteLine("Inventario vacio.\n");
                return;
            }

            Console.WriteLine("=== INVENTARIO ACTUAL ===");
            foreach (var nombre in productos.OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
            {
                int unidades = stock.ContainsKey(nombre) ? stock[nombre] : 0;
                Console.WriteLine($"- {nombre,-20} => {unidades,4}");
            }

            int total = stock.Values.Sum();
            Console.WriteLine($"------------------------------");
            Console.WriteLine($"Total de unidades: {total}\n");
        }

        // ------------------------------------------------------------
        // iv. Mostrar últimas N acciones
        // ------------------------------------------------------------
        public void MostrarUltimasAcciones(int cantidad)
        {
            if (historial.Count == 0)
            {
                Console.WriteLine("No hay acciones registradas.\n");
                return;
            }

            Console.WriteLine($"=== ÚLTIMAS {Math.Min(cantidad, historial.Count)} ACCIONES ===");
            foreach (string accion in historial.Take(cantidad))
                Console.WriteLine(accion);
            Console.WriteLine();
        }

        // ------------------------------------------------------------
        // MÉTODOS AUXILIARES PRIVADOS
        // ------------------------------------------------------------
        private string LeerTexto(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string input = Console.ReadLine()?.Trim() ?? "";
                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine("Entrada invalida. Intente nuevamente.\n");
            }
        }

        private int LeerEnteroNoNegativo(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string input = Console.ReadLine()?.Trim();
                if (int.TryParse(input, out int numero) && numero >= 0)
                    return numero;

                Console.WriteLine("Debe ingresar un numero entero mayor o igual a 0.\n");
            }
        }

        private int LeerEnteroEnRango(string mensaje, int min, int max)
        {
            while (true)
            {
                Console.Write(mensaje);
                string input = Console.ReadLine()?.Trim();
                if (int.TryParse(input, out int numero) && numero >= min && numero <= max)
                    return numero;

                Console.WriteLine($"Debe ingresar un numero entre {min} y {max}.\n");
            }
        }

        private bool ContieneProducto(string nombre)
        {
            return productos.Any(p => string.Equals(p, nombre, StringComparison.OrdinalIgnoreCase));
        }
    #endregion

    }
}
