using System;
using System.Collections;
using System.Diagnostics;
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

            ////Variables

            //const int DIAS = 7;
            //const int SEMANAS = 5;
            //const int DIAS_DEL_MES = 31;

            //int[,] temperatura = new int[SEMANAS, DIAS];

            //string[] nombresDias =
            //{
            //  "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo"
            //};

            //Random random = new Random();
            //int diaActual = 1;

            //// Cargar matriz con temperaturas aleatorias
            //for (int semana = 0; semana < SEMANAS; semana++)
            //{
            //    for (int dia = 0; dia < DIAS; dia++)
            //    {
            //        if (diaActual <= DIAS_DEL_MES)
            //        {
            //            temperatura[semana, dia] = random.Next(7,39);
            //            diaActual++;
            //        }
            //        else
            //        {
            //            temperatura[semana, dia] = -1;
            //        }
            //    }
            //}

            ////Imprimir las temperaturas de mayo utilizando mi metodo auxiliar.
            //aux.ImprimirTabla("Temperatura de la cabina de pago", temperatura);

            ////A) max y min  en temperaturas.
            //Console.WriteLine("*) Máx y mín de cada semana:");
            //for (int semana = 0; semana < SEMANAS; semana++)
            //{

            //    int max = int.MinValue;
            //    int min = int.MaxValue;
            //    int diaMax = -1;
            //    int diaMin = -1;

            //    for (int dia = 0; dia < DIAS; dia++)
            //    {
            //        int temp = temperatura[semana, dia];
            //        if (temp == -1) continue; // no es un día válido

            //        if (temp > max)
            //        {
            //            max = temp;
            //            diaMax = dia;
            //        }

            //        if (temp < min)
            //        {
            //            min = temp;
            //            diaMin = dia;
            //        }
            //    }

            //    Console.WriteLine(
            //        $"Semana {semana + 1}: Máx = {max}° ({nombresDias[diaMax]}), Mín = {min}° ({nombresDias[diaMin]})");
            //}
            //Console.WriteLine();

            ////B) Promedio
            //Console.WriteLine("*) Promedio de temperatura de cada semana:");
            //for (int semana = 0; semana < SEMANAS; semana++)
            //{
            //    int suma = 0;
            //    int contador = 0;

            //    for (int dia = 0; dia < DIAS; dia++)
            //    {
            //        int temp = temperatura[semana, dia];
            //        if (temp == -1) continue;

            //        suma += temp;
            //        contador++;
            //    }

            //    double promedio = contador > 0 ? (double)suma / contador : 0;
            //    Console.WriteLine($"Semana {semana + 1}: promedio = {promedio:F2}°");
            //}
            //Console.WriteLine();

            ////C) temp mas alta del mes y su dia.
            //Console.WriteLine("*) Temperatura más alta del MES y su día:");
            //int maxMes = int.MinValue;
            //int semanaMax = -1;
            //int diaMaxMes = -1;
            //int numDiaMax = -1;


            //diaActual = 1;
            //for (int semana = 0; semana < SEMANAS; semana++)
            //{
            //    for (int dia = 0; dia < DIAS; dia++)
            //    {
            //        int temp = temperatura[semana, dia];
            //        if (temp == -1) continue;

            //        if (temp > maxMes)
            //        {
            //            maxMes = temp;
            //            semanaMax = semana;
            //            diaMaxMes = dia;
            //            numDiaMax = diaActual;
            //        }

            //        diaActual++;
            //    }
            //}

            //Console.WriteLine(
            //    $"La temperatura más alta del mes fue {maxMes}° el día {nombresDias[diaMaxMes]} {numDiaMax} de mayo (semana {semanaMax + 1}).");

            #endregion

            #region Ejercicio 7
            //matriz de tablas de multiplicar del 1 al 9.

            //int[,] matriz = new int[10, 10];


            ////cargando matriz del 0 al 9
            //for (int i = 0; i < matriz.GetLength(0); i++) 
            //{
            //    matriz[i, 0] = i;
            //    matriz[0, i] = i;
            //}

            ////Cargando toda la matriz.
            //for(int fila = 1; fila < matriz.GetLength(0); fila++)
            //{
            //    for (int col = 1; col < matriz.GetLength(1); col++)
            //    {
            //        matriz[fila, col] = matriz[fila, 0] * matriz[0, col];
            //    }
            //}

            ////mostrando matriz.
            //aux.ImprimirTabla("tablas de multiplicar (1-9)", matriz);

            #endregion

            #region Ejercicio 8
            string[,] matriz = new string[10,10];


            #endregion
        }

    }
}
