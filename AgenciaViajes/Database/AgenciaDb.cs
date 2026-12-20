using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using AgenciaViajes.Models;
using Microsoft.Data.Sqlite;

namespace AgenciaViajes.Database
{
    /// <summary>
    /// Todo el acceso a SQLite está aquí. Todas las consultas usan parámetros (@nombre, @id...).
    /// </summary>
    public class AgenciaDb
    {
        private const string FormatoFecha = "yyyy-MM-dd";
        private readonly string _cadenaConexion;

        public AgenciaDb()
        {
            // agencia.db se copia junto al .exe (Copy to Output Directory = Copy if newer)
            string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "agencia.db");
            _cadenaConexion = "Data Source=" + ruta;
        }

        private SqliteConnection AbrirConexion()
        {
            SqliteConnection con = new SqliteConnection(_cadenaConexion);
            con.Open();
            using (SqliteCommand cmd = con.CreateCommand())
            {
                cmd.CommandText = "PRAGMA foreign_keys = ON;";
                cmd.ExecuteNonQuery();
            }
            return con;
        }

        // ============================================================
        //  Creación de tablas
        // ============================================================
        public void Inicializar()
        {
            using (SqliteConnection con = AbrirConexion())
            {
                // Tabla principal
                using (SqliteCommand cmd = con.CreateCommand())
                {
                    cmd.CommandText =
                        @"CREATE TABLE IF NOT EXISTS Destinos (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Nombre TEXT NOT NULL,
                            Pais TEXT NOT NULL,
                            Continente TEXT NOT NULL
                          );";
                    cmd.ExecuteNonQuery();
                }

                // Tabla secundaria (relación 1:N con Destinos)
                using (SqliteCommand cmd = con.CreateCommand())
                {
                    cmd.CommandText =
                        @"CREATE TABLE IF NOT EXISTS Viajes (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Nombre TEXT NOT NULL,
                            DestinoId INTEGER NOT NULL,
                            Precio REAL NOT NULL,
                            Fecha TEXT NOT NULL,
                            DuracionDias INTEGER NOT NULL,
                            Plazas INTEGER NOT NULL,
                            FOREIGN KEY (DestinoId) REFERENCES Destinos(Id) ON DELETE CASCADE
                          );";
                    cmd.ExecuteNonQuery();
                }

                // Si la base de datos está vacía se cargan datos de ejemplo
                using (SqliteCommand cmd = con.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM Destinos;";
                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                        SembrarDatosEjemplo(con);
                }
            }
        }

        private void SembrarDatosEjemplo(SqliteConnection con)
        {
            using (SqliteTransaction tx = con.BeginTransaction())
            {
                List<int> idsDestinos = new List<int>();

                foreach (var d in DatosEjemplo.Destinos)
                {
                    using (SqliteCommand cmd = con.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "INSERT INTO Destinos (Nombre, Pais, Continente) VALUES (@nombre, @pais, @continente);";
                        cmd.Parameters.AddWithValue("@nombre", d.Nombre);
                        cmd.Parameters.AddWithValue("@pais", d.Pais);
                        cmd.Parameters.AddWithValue("@continente", d.Continente);
                        cmd.ExecuteNonQuery();
                    }
                    using (SqliteCommand cmdId = con.CreateCommand())
                    {
                        cmdId.Transaction = tx;
                        cmdId.CommandText = "SELECT last_insert_rowid();";
                        idsDestinos.Add(Convert.ToInt32(cmdId.ExecuteScalar()));
                    }
                }

                foreach (var v in DatosEjemplo.Viajes)
                {
                    using (SqliteCommand cmd = con.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText =
                            "INSERT INTO Viajes (Nombre, DestinoId, Precio, Fecha, DuracionDias, Plazas) " +
                            "VALUES (@nombre, @destinoId, @precio, @fecha, @dias, @plazas);";
                        cmd.Parameters.AddWithValue("@nombre", v.Nombre);
                        cmd.Parameters.AddWithValue("@destinoId", idsDestinos[v.DestinoIndice]);
                        cmd.Parameters.AddWithValue("@precio", v.Precio);
                        cmd.Parameters.AddWithValue("@fecha", v.Fecha);
                        cmd.Parameters.AddWithValue("@dias", v.Dias);
                        cmd.Parameters.AddWithValue("@plazas", v.Plazas);
                        cmd.ExecuteNonQuery();
                    }
                }

                tx.Commit();
            }
        }

        // ============================================================
        //  DESTINOS
        // ============================================================

        // Listar destinos, filtrando por texto (ciudad o país)
        public List<Destino> ObtenerDestinos(string filtro)
        {
            List<Destino> lista = new List<Destino>();
            using (SqliteConnection con = AbrirConexion())
            using (SqliteCommand cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT Id, Nombre, Pais, Continente FROM Destinos " +
                    "WHERE Nombre LIKE @filtro OR Pais LIKE @filtro ORDER BY Nombre;";
                cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

                using (SqliteDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        lista.Add(new Destino
                        {
                            Id = r.GetInt32(0),
                            Nombre = r.GetString(1),
                            Pais = r.GetString(2),
                            Continente = r.GetString(3)
                        });
                    }
                }
            }
            return lista;
        }

        // Insertar nuevo destino; devuelve su Id
        public int InsertarDestino(Destino d)
        {
            using (SqliteConnection con = AbrirConexion())
            {
                using (SqliteCommand cmd = con.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO Destinos (Nombre, Pais, Continente) VALUES (@nombre, @pais, @continente);";
                    cmd.Parameters.AddWithValue("@nombre", d.Nombre);
                    cmd.Parameters.AddWithValue("@pais", d.Pais);
                    cmd.Parameters.AddWithValue("@continente", d.Continente);
                    cmd.ExecuteNonQuery();
                }
                using (SqliteCommand cmdId = con.CreateCommand())
                {
                    cmdId.CommandText = "SELECT last_insert_rowid();";
                    return Convert.ToInt32(cmdId.ExecuteScalar());
                }
            }
        }

        public void ActualizarDestino(Destino d)
        {
            using (SqliteConnection con = AbrirConexion())
            using (SqliteCommand cmd = con.CreateCommand())
            {
                cmd.CommandText = "UPDATE Destinos SET Nombre=@nombre, Pais=@pais, Continente=@continente WHERE Id=@id;";
                cmd.Parameters.AddWithValue("@nombre", d.Nombre);
                cmd.Parameters.AddWithValue("@pais", d.Pais);
                cmd.Parameters.AddWithValue("@continente", d.Continente);
                cmd.Parameters.AddWithValue("@id", d.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public int ContarViajesDeDestino(int destinoId)
        {
            using (SqliteConnection con = AbrirConexion())
            using (SqliteCommand cmd = con.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Viajes WHERE DestinoId=@id;";
                cmd.Parameters.AddWithValue("@id", destinoId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Elimina el destino y, antes, sus viajes (todo en una transacción)
        public void EliminarDestino(int id)
        {
            using (SqliteConnection con = AbrirConexion())
            using (SqliteTransaction tx = con.BeginTransaction())
            {
                using (SqliteCommand cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "DELETE FROM Viajes WHERE DestinoId=@id;";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                using (SqliteCommand cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "DELETE FROM Destinos WHERE Id=@id;";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
        }

        // ============================================================
        //  VIAJES
        // ============================================================

        // Cargar viajes filtrados por destino seleccionado, texto y precio máximo.
        // Si destinoId o precioMax son null, ese filtro no se aplica.
        public List<Viaje> ObtenerViajes(int? destinoId, string texto, double? precioMax)
        {
            List<Viaje> lista = new List<Viaje>();
            using (SqliteConnection con = AbrirConexion())
            using (SqliteCommand cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT v.Id, v.Nombre, v.DestinoId, d.Nombre, v.Precio, v.Fecha, v.DuracionDias, v.Plazas " +
                    "FROM Viajes v INNER JOIN Destinos d ON d.Id = v.DestinoId " +
                    "WHERE (@destinoId IS NULL OR v.DestinoId = @destinoId) " +
                    "AND v.Nombre LIKE @texto " +
                    "AND (@precioMax IS NULL OR v.Precio <= @precioMax) " +
                    "ORDER BY v.Fecha, v.Nombre;";
                cmd.Parameters.AddWithValue("@destinoId", (object)destinoId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");
                cmd.Parameters.AddWithValue("@precioMax", (object)precioMax ?? DBNull.Value);

                using (SqliteDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        lista.Add(new Viaje
                        {
                            Id = r.GetInt32(0),
                            Nombre = r.GetString(1),
                            DestinoId = r.GetInt32(2),
                            DestinoNombre = r.GetString(3),
                            Precio = r.GetDouble(4),
                            Fecha = DateTime.ParseExact(r.GetString(5), FormatoFecha, CultureInfo.InvariantCulture),
                            DuracionDias = r.GetInt32(6),
                            Plazas = r.GetInt32(7)
                        });
                    }
                }
            }
            return lista;
        }

        // Insertar nuevo registro en SQLite
        public void InsertarViaje(Viaje v)
        {
            using (SqliteConnection con = AbrirConexion())
            using (SqliteCommand cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    "INSERT INTO Viajes (Nombre, DestinoId, Precio, Fecha, DuracionDias, Plazas) " +
                    "VALUES (@nombre, @destinoId, @precio, @fecha, @dias, @plazas);";
                AnadirParametrosViaje(cmd, v);
                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarViaje(Viaje v)
        {
            using (SqliteConnection con = AbrirConexion())
            using (SqliteCommand cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    "UPDATE Viajes SET Nombre=@nombre, DestinoId=@destinoId, Precio=@precio, " +
                    "Fecha=@fecha, DuracionDias=@dias, Plazas=@plazas WHERE Id=@id;";
                AnadirParametrosViaje(cmd, v);
                cmd.Parameters.AddWithValue("@id", v.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarViaje(int id)
        {
            using (SqliteConnection con = AbrirConexion())
            using (SqliteCommand cmd = con.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Viajes WHERE Id=@id;";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static void AnadirParametrosViaje(SqliteCommand cmd, Viaje v)
        {
            cmd.Parameters.AddWithValue("@nombre", v.Nombre);
            cmd.Parameters.AddWithValue("@destinoId", v.DestinoId);
            cmd.Parameters.AddWithValue("@precio", v.Precio);
            cmd.Parameters.AddWithValue("@fecha", v.Fecha.ToString(FormatoFecha, CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@dias", v.DuracionDias);
            cmd.Parameters.AddWithValue("@plazas", v.Plazas);
        }
    }
}
