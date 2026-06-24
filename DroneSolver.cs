using System;
using System.Collections.Generic;

public class DroneSolver
{
    private readonly int _n;
    private readonly int[,] _board;
    private readonly int[] _dx = { 2, 2, -2, -2, 1, 1, -1, -1 };
    private readonly int[] _dy = { 1, -1, 1, -1, 2, -2, 2, -2 };

    public int ReachableCount { get; private set; }
    public List<(int Step, int X, int Y)> Path { get; } = new();

    public DroneSolver(int n)
    {
        _n = n;
        _board = new int[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                _board[i, j] = -1; // -1 = libre/no visitada
    }

    public int[,] GetBoard() => _board;

    public bool Solve(int startX, int startY)
    {
        // 1) contar parcelas alcanzables desde el despegue
        ReachableCount = CountReachable(startX, startY);

        // 2) iniciar recursión
        return Backtrack(startX, startY, 0);
    }

    private int CountReachable(int sx, int sy)
    {
        bool[,] visited = new bool[_n, _n];
        return DFSReachable(sx, sy, visited);
    }

    private int DFSReachable(int x, int y, bool[,] visited)
    {
        if (x < 0 || x >= _n || y < 0 || y >= _n) return 0;
        if (visited[x, y]) return 0;

        visited[x, y] = true;
        int count = 1;

        for (int k = 0; k < 8; k++)
        {
            int nx = x + _dx[k];
            int ny = y + _dy[k];
            count += DFSReachable(nx, ny, visited);
        }

        return count;
    }

    private bool Backtrack(int x, int y, int step)
    {
        _board[x, y] = step;
        Path.Add((step, x, y));

        if (step == ReachableCount - 1)
            return true; // cubrió todas las alcanzables

        // generar candidatos libres
        var candidates = new List<(int X, int Y, int Degree)>();

        for (int k = 0; k < 8; k++)
        {
            int nx = x + _dx[k];
            int ny = y + _dy[k];

            if (nx < 0 || nx >= _n || ny < 0 || ny >= _n) continue;
            if (_board[nx, ny] != -1) continue; // ya pisada

            int degree = CountDegree(nx, ny);
            candidates.Add((nx, ny, degree));
        }

        // ordenar por menor grado (heurística obligatoria)
        candidates.Sort((a, b) => a.Degree.CompareTo(b.Degree));

        foreach (var c in candidates)
        {
            if (Backtrack(c.X, c.Y, step + 1))
                return true;
        }

        // backtracking: deshacer este paso
        _board[x, y] = -1;
        Path.RemoveAt(Path.Count - 1);
        return false;
    }

    private int CountDegree(int x, int y)
    {
        int count = 0;
        for (int k = 0; k < 8; k++)
        {
            int nx = x + _dx[k];
            int ny = y + _dy[k];

            if (nx < 0 || nx >= _n || ny < 0 || ny >= _n) continue;
            if (_board[nx, ny] == -1) count++;
        }
        return count;
    }
}
