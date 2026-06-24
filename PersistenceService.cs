using System;
using System.Collections.Generic;
using Npgsql;
using Microsoft.Extensions.Configuration;

public static class PersistenceService
{
    public static int SaveRun(
        IConfiguration config,
        int n,
        int startX,
        int startY,
        List<(int Step, int X, int Y)> path)
    {
        string connectionString = config.GetConnectionString("Postgres");

        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        using var tx = conn.BeginTransaction();

        try
        {
            // 1) insertar master y recuperar id
            int idMaster;
            using (var cmdMaster = conn.CreateCommand())
            {
                cmdMaster.Transaction = tx;
                cmdMaster.CommandText = @"
                    INSERT INTO tb_master_control (tamano_terreno, coordenada_x, coordenada_y)
                    VALUES (@Tamano, @X, @Y)
                    RETURNING id;
                ";

                cmdMaster.Parameters.AddWithValue("@Tamano", n);
                cmdMaster.Parameters.AddWithValue("@X", startX);
                cmdMaster.Parameters.AddWithValue("@Y", startY);

                idMaster = Convert.ToInt32(cmdMaster.ExecuteScalar());
            }

            // 2) insertar detalle con while + ofuscación
            int i = 0;
            while (i < path.Count)
            {
                var move = path[i];
                int realStep = move.Step;

                int storedStep = realStep % 2 == 0
                    ? realStep * 2   // par -> x2
                    : -realStep;     // impar -> negativo

                using var cmdDet = conn.CreateCommand();
                cmdDet.Transaction = tx;
                cmdDet.CommandText = @"
                    INSERT INTO tb_det_log (id_master, paso, coordenada_x, coordenada_y)
                    VALUES (@Master, @Paso, @X, @Y);
                ";

                cmdDet.Parameters.AddWithValue("@Master", idMaster);
                cmdDet.Parameters.AddWithValue("@Paso", storedStep);
                cmdDet.Parameters.AddWithValue("@X", move.X);
                cmdDet.Parameters.AddWithValue("@Y", move.Y);

                cmdDet.ExecuteNonQuery();

                i++;
            }

            tx.Commit();
            return idMaster;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static void ShowLastFiveReconstructed(IConfiguration config, int idMaster)
    {
        string connectionString = config.GetConnectionString("Postgres");

        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT paso, coordenada_x, coordenada_y
            FROM tb_det_log
            WHERE id_master = @Master
            ORDER BY id DESC
            LIMIT 5;
        ";

        cmd.Parameters.AddWithValue("@Master", idMaster);

        using var reader = cmd.ExecuteReader();

        Console.WriteLine("\nÚltimos 5 pasos (reconstruidos):");

        while (reader.Read())
        {
            int storedStep = reader.GetInt32(0);
            int x = reader.GetInt32(1);
            int y = reader.GetInt32(2);

            int realStep;
            if (storedStep < 0)
                realStep = -storedStep;      // impar
            else
                realStep = storedStep / 2;   // par

            Console.WriteLine($"Paso real: {realStep}, X={x}, Y={y}");
        }
    }
}
