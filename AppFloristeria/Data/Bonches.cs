using AppFloristeria.Models;
using Microsoft.Data.Sqlite;
using Dapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppFloristeria.Data
{
    internal class Bonches
    {
        private SqliteConnection SqliteConnection;

        public Bonches(string nombreBdd)
        {
            string rutaBdd = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), nombreBdd);

            SqliteConnection = new SqliteConnection($"Data Source={rutaBdd}");
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Bonches (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            CajaId INTEGER NOT NULL REFERENCES Cajas(Id),
                            VariedadId INTEGER NOT NULL REFERENCES Variedades(Id),
                            Bloque TEXT NOT NULL,
                            Cosechador TEXT NOT NULL,
                            Tallos INTEGER NOT NULL,
                            LongitudCm INTEGER NOT NULL,
                            Rechazado INTEGER NOT NULL,
                            CausaRechazo TEXT
                        );";
            SqliteConnection.Execute(sql);
        }

        public static int TallosPorLongitud(int longitudCm)
        {
            return longitudCm >= 80 ? 20 : 25;
        }

        public Bonche Insertar(Bonche bonche)
        {
            Validar(bonche);

            string sql = @"INSERT INTO Bonches (CajaId, VariedadId, Bloque, Cosechador, Tallos, LongitudCm, Rechazado, CausaRechazo)
                           VALUES (@CajaId, @VariedadId, @Bloque, @Cosechador, @Tallos, @LongitudCm, @Rechazado, @CausaRechazo);
                           SELECT last_insert_rowid();";
            bonche.Id = SqliteConnection.ExecuteScalar<int>(sql, bonche);
            return bonche;
        }

        public List<Bonche> LeerPorCaja(int cajaId)
        {
            string sql = @"SELECT b.*, v.Nombre AS VariedadNombre
                           FROM Bonches b
                           JOIN Variedades v ON v.Id = b.VariedadId
                           WHERE b.CajaId = @CajaId
                           ORDER BY b.Id;";
            return SqliteConnection.Query<Bonche>(sql, new { CajaId = cajaId }).AsList();
        }

        public bool Actualizar(Bonche bonche)
        {
            Validar(bonche);

            string sql = @"UPDATE Bonches
                           SET VariedadId = @VariedadId, Bloque = @Bloque, Cosechador = @Cosechador,
                               Tallos = @Tallos, LongitudCm = @LongitudCm,
                               Rechazado = @Rechazado, CausaRechazo = @CausaRechazo
                           WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, bonche) > 0;
        }

        public bool Eliminar(Bonche bonche)
        {
            ValidarCajaAbierta(bonche.CajaId);
            return SqliteConnection.Execute(@"DELETE FROM Bonches WHERE Id = @Id;", new { Id = bonche.Id }) > 0;
        }

        public List<Bonche> LeerRechazados()
        {
            string sql = @"SELECT b.*, v.Nombre AS VariedadNombre
                           FROM Bonches b
                           JOIN Variedades v ON v.Id = b.VariedadId
                           WHERE b.Rechazado = 1
                           ORDER BY b.Id DESC;";
            return SqliteConnection.Query<Bonche>(sql).AsList();
        }

        public int ContarTodos()
        {
            return SqliteConnection.ExecuteScalar<int>(@"SELECT COUNT(*) FROM Bonches;");
        }

        public List<string> RechazosPorCausa()
        {
            string sql = @"SELECT CausaRechazo || ': ' || COUNT(*) || ' bonches, ' || SUM(Tallos) || ' tallos'
                           FROM Bonches
                           WHERE Rechazado = 1
                           GROUP BY CausaRechazo
                           ORDER BY COUNT(*) DESC;";
            return SqliteConnection.Query<string>(sql).AsList();
        }


        private void Validar(Bonche bonche)
        {
            Caja caja = ValidarCajaAbierta(bonche.CajaId);

            Variedad variedad = SqliteConnection.QueryFirstOrDefault<Variedad>(
                @"SELECT * FROM Variedades WHERE Id = @Id;", new { Id = bonche.VariedadId });
            if (variedad == null)
                throw new Exception("Seleccione la variedad.");

            if (string.IsNullOrWhiteSpace(bonche.Bloque))
                throw new Exception("El bloque es obligatorio.");
            if (string.IsNullOrWhiteSpace(bonche.Cosechador))
                throw new Exception("El cosechador es obligatorio.");

            if (bonche.LongitudCm < variedad.LongitudMinCm || bonche.LongitudCm > variedad.LongitudMaxCm)
                throw new Exception("La longitud de " + variedad.Nombre + " debe estar entre "
                                    + variedad.LongitudMinCm + " y " + variedad.LongitudMaxCm + " cm.");

            bonche.Tallos = TallosPorLongitud(bonche.LongitudCm);

            if (bonche.Rechazado && string.IsNullOrWhiteSpace(bonche.CausaRechazo))
                throw new Exception("Indique la causa del rechazo.");
            if (!bonche.Rechazado)
                bonche.CausaRechazo = null;

            if (!bonche.Rechazado)
            {
                int validos = SqliteConnection.ExecuteScalar<int>(
                    @"SELECT COUNT(*) FROM Bonches WHERE CajaId = @CajaId AND Rechazado = 0 AND Id <> @Id;",
                    new { CajaId = bonche.CajaId, Id = bonche.Id });

                int maximo = Cajas.MaximoBonches(caja.TipoCaja);
                if (validos >= maximo)
                    throw new Exception("La caja " + caja.TipoCaja + " ya tiene " + validos
                                        + " bonches. Máximo permitido: " + maximo + ".");
            }
        }

        private Caja ValidarCajaAbierta(int cajaId)
        {
            Caja caja = SqliteConnection.QueryFirstOrDefault<Caja>(
                @"SELECT * FROM Cajas WHERE Id = @Id;", new { Id = cajaId });
            if (caja == null)
                throw new Exception("La caja no existe.");
            if (caja.Estado == "Cerrada")
                throw new Exception("La caja está cerrada y no se puede modificar. Primero reábrala.");
            return caja;
        }
    }
}
