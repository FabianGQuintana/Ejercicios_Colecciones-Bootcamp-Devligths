using System;
using System.Collections;
using System.Reflection.PortableExecutable;

namespace Ejercicios_Colecciones
{
    class Mainclass
    {
        public static void Main(string[] args)
        {
            AuxClass aux = new AuxClass();

            #region Ejercicio 1
            //decimal promedio = 0.0m;
            //decimal suma = 0.0m;
            //decimal[] notas = { 7.5m, 8.0m, 5.0m, 5.5m, 6.0m, 9.0m, 10.0m, 3.5m, 8.0m, 6.0m, 8.5m };

            //Console.Write("Las notas del alumno son:\n");
            //for (int i = 0; i < notas.Length; i++)
            //{
            //    Console.Write($"Nota {i + 1} : {notas[i]}\n");

            //    suma += notas[i];
            //}

            //promedio = suma / notas.Length;
            //Console.WriteLine($"El promedio de las notas es: {promedio}");
            #endregion

            #region Ejercicio 2
            //int mayores = 0, menores = 0;

            //int[] edades = { 12, 10, 18, 20, 6, 45, 36, 20, 70, 7, 32, 56, 71, 21, 22, 6, 2, 90, 43, 78 };
            //for (int i = 0; i < edades.Length; i++)
            //{
            //    if (edades[i] > 17)
            //    {
            //        mayores++;
            //    }
            //    else
            //    {
            //        menores++;
            //    }
            //}
            //Console.WriteLine($"Cantidad de mayores de edad: {mayores}");
            //Console.WriteLine($"Cantidad de menores de edad: {menores}");
            #endregion

            #region Ejercicio 3

            //variables
            //string[] nombresestudiantes =
            //     { "fernando", "luis", "carlos", "ana", "juan", "lucía", "pedro", "sofía", "maximiliano", "elena" };

            //string nombremaslargo = nombresestudiantes[0];
            //string nombremascorto = nombresestudiantes[0];

            //for (int i = 1; i < nombresestudiantes.Length; i++)
            //{
            //    if (nombresestudiantes[i].Length > nombremaslargo.Length)
            //    {
            //        nombremaslargo = nombresestudiantes[i];
            //    }

            //    if (nombresestudiantes[i].Length < nombremascorto.Length)
            //    {
            //        nombremascorto = nombresestudiantes[i];
            //    }
            //}

            //Console.WriteLine($"el nombre con mas letras es: {nombremaslargo}");
            //Console.WriteLine($"el nombre con menos letras es: {nombremascorto}");
            #endregion

            #region Ejercicio 4
            //Console.WriteLine("===============================");
            //Console.WriteLine("Bienvenido al supermercado");
            //Console.WriteLine("===============================");

            //// variables
            //string salir = "";
            //List<string> productosComprados = new List<string>();
            //List<string> productoAgregado = new List<string>();
            //List<string> productos = new List<string>()
            //    {
            //        "pan",
            //        "manzana",
            //        "banana",
            //        "limon",
            //        "pera",
            //        "zapatilla",
            //        "laptop"
            //    };

            //// Cuerpo
            //do
            //{
            //    Console.Write("Ingrese el producto que quiera comprar:");
            //    string productoInput = Console.ReadLine()?.Trim().ToLower() ?? string.Empty;

            //    if (!string.IsNullOrWhiteSpace(productoInput) && productos.Contains(productoInput))
            //    {
            //        if (productoAgregado.Contains(productoInput))
            //        {
            //            Console.Clear();
            //            Console.WriteLine("======================================================================");
            //            Console.WriteLine($"Ha Comprado el producto: {productoInput}");
            //            Console.WriteLine("======================================================================");

            //        }

            //        Console.Clear();
            //        Console.WriteLine("======================================================================");
            //        Console.WriteLine($"Ha Comprado el producto: {productoInput}");
            //        Console.WriteLine("======================================================================");

            //        productos.Remove(productoInput);
            //        productosComprados.Add(productoInput);
            //    }
            //    else if (!string.IsNullOrWhiteSpace(productoInput) && !productos.Contains(productoInput))
            //    {
            //        Console.Clear();
            //        Console.WriteLine("El producto no estaba en la lista.");
            //        Console.WriteLine($"Se ha agregado el producto: {productoInput}");

            //        productos.Add(productoInput);
            //        productoAgregado.Add(productoInput);
            //    }
            //    else
            //    {
            //        Console.WriteLine("ERROR: Valor ingresado invalido.");
            //    }

            //    Console.Write("\nQuiere seguir comprando?\nIngrese cualquier tecla.\nCaso contrario Ingrese 'FIN'. ");
            //    salir = Console.ReadLine()?.Trim().ToLower() ?? string.Empty;

            //} while (salir != "fin");

            //Console.Clear();
            //aux.ImprimirTabla("Productos NO COMPRADOS", productos);

            //Thread.Sleep(2000);
            //aux.ImprimirTabla("Productos Comprados que NO estaban en la lista", productoAgregado);

            //Thread.Sleep(2000);
            //aux.ImprimirTabla("Productos Comprados por usted", productosComprados);

            //Console.WriteLine("Finalizando Programa");
            #endregion

            #region Ejercicio 5
            ////Matriz 5x5

            //char[,] matriz = new char[5, 5];

            //// Rellenar la matriz
            //for (int i = 0; i < matriz.GetLength(0); i++)
            //{
            //    for (int j = 0; j < matriz.GetLength(1); j++)
            //    {
            //        if ((i + j) % 2 == 0)
            //        {

            //            matriz[i, j] = 'P';
            //        }
            //        else
            //        {
            //            matriz[i, j] = 'I';
            //        }
            //    }
            //}

            //// Imprimir la matriz
            //Console.WriteLine("Matriz 5x5:\n");
            //for (int i = 0; i < matriz.GetLength(0); i++)
            //{
            //    for (int j = 0; j < matriz.GetLength(1); j++)
            //    {
            //        Console.Write(matriz[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region Ejercicio 6

            #endregion
        }

    }
}
