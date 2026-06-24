using System;
using System.IO;
using Microsoft.Extensions.Configuration;

class Program
{
    static void Main()
    {
        // 1) mostrar enunciado
        Console.WriteLine("=== ENUNCIADO ===");
        Console.WriteLine(File.ReadAllText("enunciado.txt"));
        Console.WriteLine("=================\n");

        // 2) cargar configuración
        var config = LoadConfig();

        // 3) pedir N y coordenadas
        int n = LeerEntero("Ingrese tamaño del terreno N (>=1): ");
        while (n < 1)
        {
            Console.WriteLine("N debe ser >= 1.");
            n = LeerEntero("Ingrese tamaño del terreno N (>=1): ");
        }

        int x = LeerEnteroEnRango("Fila inicial (X): ", 0, n - 1);
        int y = LeerEnteroEnRango("Columna inicial (Y): ", 0, n - 1);

        // 4) resolver recorrido con DroneSolver
        var solver = new DroneSolver(n);
        bool ok = solver.Solve(x, y);

        var board = solver.GetBoard();

        if (!ok)
        {
            Console.WriteLine("\nSIN SOLUCIÓN: no existe ruta que cubra todas las parcelas alcanzables sin repetir.");
            DibujarMatriz(board);
            return;
        }

        Console.WriteLine("\nRecorrido exitoso. Matriz resultante:");
        DibujarMatriz(board);

        // 5) guardar en PostgreSQL con transacción + ofuscación
        int idMaster = PersistenceService.SaveRun(config, n, x, y, solver.Path);
        Console.WriteLine($"\nGuardado en PostgreSQL. ID master generado: {idMaster}");

        // 6) reporte inverso: últimos 5 pasos reconstruidos
        PersistenceService.ShowLastFiveReconstructed(config, idMaster);
    }

    // ------------------------------
    // CONFIG
    // ------------------------------

    static IConfiguration LoadConfig()
    {
        return new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
    }

    // ------------------------------
    // VALIDACIONES
    // ------------------------------

    static int LeerEntero(string mensaje)
    {
        int valor;
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out valor))
                return valor;

            Console.WriteLine("Error: ingrese un número válido.");
        }
    }

    static int LeerEnteroEnRango(string mensaje, int min, int max)
    {
        int valor;
        while (true)
        {
            valor = LeerEntero(mensaje);
            if (valor >= min && valor <= max)
                return valor;

            Console.WriteLine($"Error: debe estar entre {min} y {max}.");
        }
    }

    // ------------------------------
    // DIBUJO DE MATRIZ
    // ------------------------------

    static void DibujarMatriz(int[,] board)
    {
        int n = board.GetLength(0);
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (board[i, j] == -1)
                    Console.Write(".\t");
                else
                    Console.Write(board[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
}
