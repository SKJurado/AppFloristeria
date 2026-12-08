using Microsoft.Data.Sqlite;
using Dapper;
using AppFloristeria.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppFloristeria.Data
{
    internal class Cajas
    {
        private SqliteConnection SqliteConnection;

        public Cajas(string nombreBdd)
        {
            string rutaBdd = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), nombreBdd);

            SqliteConnection = new SqliteConnection($"Data Source={rutaBdd}");
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Cajas (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Cliente TEXT NOT NULL,
                            TipoCaja TEXT NOT NULL,
                            CodigoEtiqueta TEXT NOT NULL UNIQUE,
                            Estado TEXT NOT NULL,
                            FechaCierre TEXT,
                            MotivoReapertura TEXT
                        );";
            SqliteConnection.Execute(sql);
        }

        // Regla: QB maximo 4 bonches, HB maximo 8
        public static int MaximoBonches(string tipoCaja)
        {
            return tipoCaja == "HB" ? 8 : 4;
        }

        public Caja Insertar(Caja caja)
        {
            Validar(caja);
            caja.Estado = "Armando";

            string sql = @"INSERT INTO Cajas (Cliente, TipoCaja, CodigoEtiqueta, Estado)
                           VALUES (@Cliente, @TipoCaja, @CodigoEtiqueta, @Estado);
                           SELECT last_insert_rowid();";
            caja.Id = SqliteConnection.ExecuteScalar<int>(sql, caja);
            return caja;
        }

        public List<Caja> Leer()
        {
            string sql = @"SELECT * FROM Cajas ORDER BY Id DESC;";
            return SqliteConnection.Query<Caja>(sql).AsList();
        }

        public Caja LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Cajas WHERE Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Caja>(sql, new { Id = id });
        }

        public bool Actualizar(Caja caja)
        {
            Caja actual = LeerPorId(caja.Id);
            if (actual.Estado == "Cerrada")
                throw new Exception("La caja está cerrada y no se puede editar. Primero reábrala.");

            Validar(caja);

            // No se puede pasar de HB a QB si ya tiene mas de 4 bonches validos
            int validos = ContarBonches(caja.Id, true);
            if (validos > MaximoBonches(caja.TipoCaja))
                throw new Exception("La caja tiene " + validos + " bonches y una " + caja.TipoCaja +
                                    " admite máximo " + MaximoBonches(caja.TipoCaja) + ".");

            string sql = @"UPDATE Cajas
                           SET Cliente = @Cliente, TipoCaja = @TipoCaja, CodigoEtiqueta = @CodigoEtiqueta
                           WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, caja) > 0;
        }

        // Regla: no se cierra una caja vacia ni con solo bonches rechazados
        public Caja Cerrar(int id)
        {
            Caja caja = LeerPorId(id);
            if (caja.Estado == "Cerrada")
                throw new Exception("La caja ya está cerrada.");

            int total = ContarBonches(id, false);
            int validos = ContarBonches(id, true);

            if (total == 0)
                throw new Exception("No se puede cerrar una caja vacía.");
            if (validos == 0)
                throw new Exception("No se puede cerrar una caja que solo tiene bonches rechazados.");

            caja.Estado = "Cerrada";
            caja.FechaCierre = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            string sql = @"UPDATE Cajas SET Estado = @Estado, FechaCierre = @FechaCierre WHERE Id = @Id;";
            SqliteConnection.Execute(sql, caja);
            return caja;
        }

        // Regla: para reabrir el motivo es obligatorio
        public Caja Reabrir(int id, string motivo)
        {
            if (string.IsNullOrWhiteSpace(motivo))
                throw new Exception("Debe indicar el motivo para reabrir la caja.");

            Caja caja = LeerPorId(id);
            caja.Estado = "Armando";
            caja.FechaCierre = null;
            caja.MotivoReapertura = motivo.Trim();

            string sql = @"UPDATE Cajas
                           SET Estado = @Estado, FechaCierre = NULL, MotivoReapertura = @MotivoReapertura
                           WHERE Id = @Id;";
            SqliteConnection.Execute(sql, caja);
            return caja;
        }

        public bool Eliminar(int id)
        {
            Caja caja = LeerPorId(id);
            if (caja.Estado == "Cerrada")
                throw new Exception("No se puede eliminar una caja cerrada.");

            SqliteConnection.Execute(@"DELETE FROM Bonches WHERE CajaId = @Id;", new { Id = id });
            return SqliteConnection.Execute(@"DELETE FROM Cajas WHERE Id = @Id;", new { Id = id }) > 0;
        }

        // soloValidos = true cuenta solo los bonches no rechazados
        private int ContarBonches(int cajaId, bool soloValidos)
        {
            string sql = soloValidos
                ? @"SELECT COUNT(*) FROM Bonches WHERE CajaId = @CajaId AND Rechazado = 0;"
                : @"SELECT COUNT(*) FROM Bonches WHERE CajaId = @CajaId;";
            return SqliteConnection.ExecuteScalar<int>(sql, new { CajaId = cajaId });
        }

        private void Validar(Caja caja)
        {
            if (string.IsNullOrWhiteSpace(caja.Cliente))
                throw new Exception("El cliente es obligatorio.");
            if (caja.TipoCaja != "QB" && caja.TipoCaja != "HB")
                throw new Exception("Seleccione el tipo de caja (QB o HB).");
            if (string.IsNullOrWhiteSpace(caja.CodigoEtiqueta))
                throw new Exception("El código de etiqueta es obligatorio.");

            int repetidos = SqliteConnection.ExecuteScalar<int>(
                @"SELECT COUNT(*) FROM Cajas WHERE CodigoEtiqueta = @CodigoEtiqueta AND Id <> @Id;", caja);
            if (repetidos > 0)
                throw new Exception("Ya existe otra caja con ese código de etiqueta.");
        }
    }
}
