using AppFloristeria.Models;
using Microsoft.Data.Sqlite;
using Dapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppFloristeria.Data
{
    internal class Variedades
    {
        private SqliteConnection SqliteConnection;

        public Variedades(string nombreBdd)
        {
            string rutaBdd = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), nombreBdd);

            SqliteConnection = new SqliteConnection($"Data Source={rutaBdd}");
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Variedades (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Nombre TEXT NOT NULL,
                            Color TEXT NOT NULL,
                            LongitudMinCm INTEGER NOT NULL,
                            LongitudMaxCm INTEGER NOT NULL
                        );";
            SqliteConnection.Execute(sql);

            // Si el catalogo esta vacio se cargan variedades de ejemplo
            int cantidad = SqliteConnection.ExecuteScalar<int>("SELECT COUNT(*) FROM Variedades;");
            if (cantidad == 0)
            {
                string insertar = @"INSERT INTO Variedades (Nombre, Color, LongitudMinCm, LongitudMaxCm) VALUES
                                    ('Freedom', 'Rojo', 40, 90),
                                    ('Explorer', 'Rojo', 50, 100),
                                    ('Vendela', 'Blanco', 40, 80),
                                    ('Mondial', 'Blanco', 50, 90),
                                    ('Pink Floyd', 'Rosado', 50, 90),
                                    ('Nina', 'Rosado claro', 40, 70),
                                    ('Brighton', 'Amarillo', 40, 70);";
                SqliteConnection.Execute(insertar);
            }
        }

        public List<Variedad> Leer()
        {
            string sql = @"SELECT * FROM Variedades ORDER BY Nombre;";
            return SqliteConnection.Query<Variedad>(sql).AsList();
        }

        public Variedad Insertar(Variedad variedad)
        {
            Validar(variedad);

            string sql = @"INSERT INTO Variedades (Nombre, Color, LongitudMinCm, LongitudMaxCm)
                   VALUES (@Nombre, @Color, @LongitudMinCm, @LongitudMaxCm);
                   SELECT last_insert_rowid();";
            variedad.Id = SqliteConnection.ExecuteScalar<int>(sql, variedad);
            return variedad;
        }

        public bool Actualizar(Variedad variedad)
        {
            Validar(variedad);

            int fueraDeRango = SqliteConnection.ExecuteScalar<int>(
                @"SELECT COUNT(*) FROM Bonches
          WHERE VariedadId = @Id AND (LongitudCm < @LongitudMinCm OR LongitudCm > @LongitudMaxCm);", variedad);
            if (fueraDeRango > 0)
                throw new Exception("Hay " + fueraDeRango + " bonches de esta variedad que quedarían fuera del nuevo rango.");

            string sql = @"UPDATE Variedades
                   SET Nombre = @Nombre, Color = @Color,
                       LongitudMinCm = @LongitudMinCm, LongitudMaxCm = @LongitudMaxCm
                   WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, variedad) > 0;
        }

        public bool Eliminar(int id)
        {
            int enUso = SqliteConnection.ExecuteScalar<int>(
                @"SELECT COUNT(*) FROM Bonches WHERE VariedadId = @Id;", new { Id = id });
            if (enUso > 0)
                throw new Exception("No se puede eliminar: la variedad está usada en " + enUso + " bonches.");

            return SqliteConnection.Execute(@"DELETE FROM Variedades WHERE Id = @Id;", new { Id = id }) > 0;
        }
        private void Validar(Variedad variedad)
        {
            if (string.IsNullOrWhiteSpace(variedad.Nombre))
                throw new Exception("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(variedad.Color))
                throw new Exception("El color es obligatorio.");
            if (variedad.LongitudMinCm <= 0)
                throw new Exception("La longitud mínima debe ser mayor que 0.");
            if (variedad.LongitudMaxCm < variedad.LongitudMinCm)
                throw new Exception("La longitud máxima no puede ser menor que la mínima.");

            int repetidos = SqliteConnection.ExecuteScalar<int>(
                @"SELECT COUNT(*) FROM Variedades WHERE lower(Nombre) = lower(@Nombre) AND Id <> @Id;", variedad);
            if (repetidos > 0)
                throw new Exception("Ya existe una variedad con ese nombre.");
        }
    }
}
