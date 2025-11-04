using System;
using System.Collections;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Numerics;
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
            ////matriz de tablas de multiplicar del 1 al 9.

            //int[,] matriz = new int[10, 10];


            ////cargando matriz del 0 al 9
            //for (int i = 0; i < matriz.GetLength(0); i++)
            //{
            //    matriz[i, 0] = i;
            //    matriz[0, i] = i;
            //}

            ////Cargando toda la matriz con sus resultados de operacion.
            //for (int fila = 1; fila < matriz.GetLength(0); fila++)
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
            // // Constantes
            // const int TAM = 10;
            // const int LIMITE_FALLOS = 3;
            // const int EQUIS = 25;

            // // Validación por si cambian las EQUIS
            // int maxPermitido = (TAM * TAM) / 2;
            // int cantidadX = Math.Min(EQUIS, maxPermitido);

            // //Declaramos la matriz tablero.
            // char[,] tablero = new char[TAM, TAM];

            // // Inicializar el tablero con  '*'
            // for (int fila = 0; fila < TAM; fila++)
            //     for (int col = 0; col < TAM; col++)
            //         tablero[fila, col] = '*';

            // // Colocar X's aleatorias sin repetir el lugar.
            // Random random = new Random();
            // int colocadas = 0;
            // while (colocadas < cantidadX)
            // {
            //     int fila = random.Next(0, TAM);
            //     int col = random.Next(0, TAM);

            //     if (tablero[fila, col] != 'X')
            //     {
            //         tablero[fila, col] = 'X';
            //         colocadas++;
            //     }
            // }

            // // Implementación del "juego"
            // int aciertos = 0;
            // int fallos = 0;

            // Console.WriteLine("=== BUSCA LAS X (tablero 10x10) ===");
            // Console.WriteLine($"Se escondieron {cantidadX} X. Tenés {LIMITE_FALLOS} intentos de fallo.\n");

            // while (aciertos < cantidadX && fallos < LIMITE_FALLOS)
            // {
            //     Console.Write("Filas 0-9. Ingresá fila: ");
            //     string filaInput = Console.ReadLine()?.Trim();
            //     Console.Write("Columnas 0-9. Ingresá columna: ");
            //     string colInput = Console.ReadLine()?.Trim();

            //     if (!int.TryParse(filaInput, out int fila) ||
            //         !int.TryParse(colInput, out int columna) ||
            //         fila < 0 || fila >= TAM || columna < 0 || columna >= TAM)
            //     {
            //         Console.WriteLine("Entrada inválida. Debe ser un número entre 0 y 9 para fila y columna.\n");
            //         continue; // Para que no le consuma un intento.
            //     }
            //     char celda = tablero[fila, columna];

            //     if (celda == 'x' || celda == 'o')
            //     {
            //         Console.WriteLine("Ya intentaste esa posición. Elegí otra.\n");
            //         continue; // no consume intento ni suma acierto.
            //     }

            //     if (celda == 'X')
            //     {
            //         tablero[fila, columna] = 'x'; // marcamos como encontrada.
            //         aciertos++;
            //         Console.WriteLine($"¡Acierto! Te faltan {cantidadX - aciertos} X por encontrar.\n");
            //     }
            //     else //caso '*'
            //     {
            //         tablero[fila, columna] = 'o'; // marcamos fallo solo para evitar repetir.
            //         fallos++;
            //         Console.WriteLine($"Fallaste. Intentos restantes: {LIMITE_FALLOS - fallos}\n");
            //     }
            // }

            // // Armar matriz FINAL solo con 'X' y '*'
            // char[,] tableroFinal = new char[TAM, TAM];
            // for (int fila = 0; fila < TAM; fila++)
            // {
            //     for (int col = 0; col < TAM; col++)
            //     {
            //         tableroFinal[fila, col] = (tablero[fila, col] == 'X' || tablero[fila, col] == 'x') ? 'X' : '*';
            //     }
            // }

            // Console.WriteLine(aciertos == cantidadX
            //     ? "¡Ganaste! Encontraste todas las X.\n"
            //     : "Fin del juego: te quedaste sin intentos.\n");

            // //Utilizo mi metodo aux. para mostrar la matriz char.
            //aux.ImprimirTabla("Tablero final (X reveladas)", tableroFinal);

            #endregion

            #region Ejercicio 9
            ////  Diccionario donde la clave es el nombre del alumno y el valor es su nota.
            //Dictionary<string, double> calificaciones = new Dictionary<string, double>();

            //Console.WriteLine("===== GESTOR DE CALIFICACIONES =====");

            //// --- A. Agregar alumnos y sus notas ---
            //while (true)
            //{
            //    Console.Write("Ingrese el nombre del alumno (o 'fin' para terminar): ");
            //    string nombre = Console.ReadLine()?.Trim();

            //    if (string.IsNullOrWhiteSpace(nombre))
            //    {
            //        Console.WriteLine("Nombre inválido. Intente nuevamente.");
            //        continue;
            //    }

            //    if (nombre.ToLower() == "fin")
            //        break;

            //    Console.Write($"Ingrese la nota de {nombre}: ");
            //    string notaInput = Console.ReadLine();

            //    if (!double.TryParse(notaInput, out double nota) || nota < 0 || nota > 10)
            //    {
            //        Console.WriteLine("Nota inválida. Debe ser un número entre 0 y 10.\n");
            //        continue;
            //    }

            //    if (calificaciones.ContainsKey(nombre))
            //    {
            //        Console.WriteLine("Ese alumno ya existe. ¿Desea actualizar su nota? (s/n)");
            //        string opcion = Console.ReadLine()?.Trim().ToLower();
            //        if (opcion == "s")
            //        {
            //            calificaciones[nombre] = nota;
            //            Console.WriteLine($"Nota de {nombre} actualizada a {nota:F2}.\n");
            //        }
            //    }
            //    else
            //    {
            //        calificaciones.Add(nombre, nota);
            //        Console.WriteLine($"Alumno {nombre} agregado con nota {nota:F2}.\n"); //F2 trunquea a 2 decimales el resultado.
            //    }
            //}

            //Console.Clear();
            //Console.WriteLine("===== RESULTADOS DEL CURSO =====\n");

            //if (calificaciones.Count == 0) // En caso de que se cierre el programa y no registre ningun alumno.
            //{
            //    Console.WriteLine("No se ingresaron alumnos.");
            //    return;
            //}

            //// --- B. Promedio general ---
            //double promedio = calificaciones.Values.Average(); // Values(valores) devuelve la coleccion pero solo con las notas
            //                                                   // El método .Average() es una función de LINQ (System.Linq)
            //                                                   // que calcula el promedio de los elementos numéricos en una colección.Muy bueno. 
            //Console.WriteLine($"Promedio general del curso: {promedio:F2}\n");

            //// --- C. Alumno con mejor y peor nota ---
            //double notaMax = double.MinValue;
            //double notaMin = double.MaxValue;
            //string mejorAlumno = "";
            //string peorAlumno = "";

            //foreach (var par in calificaciones)
            //{
            //    string alumno = par.Key;
            //    double nota = par.Value;

            //    if (nota > notaMax)
            //    {
            //        notaMax = nota;
            //        mejorAlumno = alumno;
            //    }

            //    if (nota < notaMin)
            //    {
            //        notaMin = nota;
            //        peorAlumno = alumno;
            //    }
            //}

            //Console.WriteLine($"Alumno con mejor nota: {mejorAlumno} ({notaMax:F2})");
            //Console.WriteLine($"Alumno con peor nota: {peorAlumno} ({notaMin:F2})\n");

            //// --- Mostrar todos los alumnos y sus notas ---
            //Console.WriteLine("===== LISTA DE ALUMNOS =====");
            //foreach (var par in calificaciones)
            //{
            //    Console.WriteLine($"- {par.Key,-15} => {par.Value:F2}");
            //}

            //Console.WriteLine("\nPrograma finalizado.");
            #endregion

            #region Ejercicio 10
            //// Creamos una cola de clientes (Queue)
            //Queue<string> colaClientes = new Queue<string>();

            //Console.WriteLine("===== SIMULADOR DE ATENCIÓN EN VENTANILLA =====\n");

            //// --- a) Encolar nombres de clientes ---
            //while (true)
            //{
            //    Console.Write("Ingrese el nombre del cliente (o 'fin' para terminar): ");
            //    string nombre = Console.ReadLine()?.Trim();

            //    if (string.IsNullOrWhiteSpace(nombre))
            //    {
            //        Console.WriteLine("Nombre invalido. Intente nuevamente.\n");
            //        continue;
            //    }

            //    if (nombre.ToLower() == "fin")
            //        break;// Estos ifs funcionan bien si unicamente hay una sola linea para ejecutar luego del if.

            //    colaClientes.Enqueue(nombre);
            //    Console.WriteLine($"Cliente '{nombre}' agregado a la cola. Total en espera: {colaClientes.Count}\n");
            //}

            //Console.Clear();
            //Console.WriteLine("===== INICIO DE ATENCION =====\n");

            //// --- b) Atender (desencolar) uno por uno ---
            //while (colaClientes.Count > 0)
            //{
            //    // c) Mostrar quién está siendo atendido y cuántos quedan
            //    string clienteAtendido = colaClientes.Dequeue(); // saca el primero
            //    Console.WriteLine($"Atendiendo a: {clienteAtendido}");
            //    Console.WriteLine($"Clientes restantes en la fila: {colaClientes.Count}\n");

            //    // Simula el tiempo de atención
            //    Thread.Sleep(1000);
            //}

            //Console.WriteLine("Todos los clientes fueron atendidos. Fin de la simulacion.");
            #endregion

            #region Ejercicio 11-EXTRA
            //MENU DEL EJERCICIO.

            while (true)
            {
                Console.WriteLine("===== INVENTARIO =====");
                Console.WriteLine("1) Agregar producto y cantidad");
                Console.WriteLine("2) Vender producto");
                Console.WriteLine("3) Mostrar inventario");
                Console.WriteLine("4) Mostrar últimas 3 acciones");
                Console.WriteLine("0) Salir");
                Console.Write("Opción: ");
                string opcion = Console.ReadLine()?.Trim();

                Console.Clear();

                switch (opcion)
                {
                    case "1":
                        aux.AgregarProducto();
                        break;
                    case "2":
                        aux.VenderProducto();
                        break;
                    case "3":
                        aux.MostrarInventario();
                        break;
                    case "4":
                        aux.MostrarUltimasAcciones(3);
                        break;
                    case "0":
                        Console.WriteLine("Saliendo del programa...");
                        return;
                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.\n");
                        break;
                }
            }
            #endregion
        }

    }
}
