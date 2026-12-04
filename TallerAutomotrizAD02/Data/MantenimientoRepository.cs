using System.Data;
using Microsoft.Data.SqlClient;
using TallerAutomotrizAD02.Models;

namespace TallerAutomotrizAD02.Data
{
    // Capa de datos: CRUD de mantenimientos con ADO.NET y consultas parametrizadas.
    public class MantenimientoRepository(IConfiguration config)
    {
        private readonly string _cs = config.GetConnectionString("TallerDb")!;

        private const string SelectBase = @"
            SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora, m.Kilometraje,
                   m.Estado, m.Observaciones, v.Placa, t.Nombre,
                   m.ClienteNombre, m.ClienteCorreo, m.ClienteTelefono, m.Atencion, m.ServiciosAdicionales,
                   v.Marca, v.Modelo
            FROM Mantenimientos m
            INNER JOIN Vehiculos v ON v.Id = m.IdVehiculo
            INNER JOIN TiposMantenimiento t ON t.Id = m.IdTipoMantenimiento";

        public List<Mantenimiento> Listar(string? correo = null)
        {
            var lista = new List<Mantenimiento>();
            using var cn = new SqlConnection(_cs);
            using var cmd = new SqlCommand(SelectBase + " WHERE (@Correo IS NULL OR m.ClienteCorreo = @Correo) ORDER BY m.Id", cn);
            cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 100).Value = (object?)correo ?? DBNull.Value;
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public Mantenimiento? ObtenerPorId(int id)
        {
            using var cn = new SqlConnection(_cs);
            using var cmd = new SqlCommand(SelectBase + " WHERE m.Id = @Id", cn);
            cmd.Parameters.AddWithValue("@Id", id);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        // Devuelve el Id generado para mostrar el código MANT-xxx.
        public int Insertar(Mantenimiento m)
        {
            using var cn = new SqlConnection(_cs);
            using var cmd = Comando(@"INSERT INTO Mantenimientos (IdVehiculo, IdTipoMantenimiento, ClienteNombre, ClienteCorreo, ClienteTelefono,
                                          Atencion, ServiciosAdicionales, Fecha, Hora, Kilometraje, Estado, Observaciones)
                                      OUTPUT INSERTED.Id
                                      VALUES (@IdVehiculo, @IdTipo, @Nombre, @Correo, @Telefono, @Atencion, @Adicionales,
                                          @Fecha, @Hora, @Km, N'Pendiente', @Obs)", cn, m);
            cn.Open();
            return (int)cmd.ExecuteScalar();
        }

        public bool Actualizar(Mantenimiento m)
        {
            using var cn = new SqlConnection(_cs);
            using var cmd = Comando(@"UPDATE Mantenimientos SET IdVehiculo = @IdVehiculo, IdTipoMantenimiento = @IdTipo,
                                          ClienteNombre = @Nombre, ClienteCorreo = @Correo, ClienteTelefono = @Telefono,
                                          Atencion = @Atencion, ServiciosAdicionales = @Adicionales,
                                          Fecha = @Fecha, Hora = @Hora, Kilometraje = @Km, Estado = @Estado, Observaciones = @Obs
                                      WHERE Id = @Id", cn, m);
            cn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int id)
        {
            using var cn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("DELETE FROM Mantenimientos WHERE Id = @Id", cn);
            cmd.Parameters.AddWithValue("@Id", id);
            cn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private static SqlCommand Comando(string sql, SqlConnection cn, Mantenimiento m)
        {
            var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@Id", m.Id);
            cmd.Parameters.AddWithValue("@IdVehiculo", m.IdVehiculo!.Value);
            cmd.Parameters.AddWithValue("@IdTipo", m.IdTipoMantenimiento!.Value);
            cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = m.ClienteNombre!.Trim();
            cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 100).Value = m.ClienteCorreo!.Trim().ToLower();
            cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 10).Value = m.ClienteTelefono!;
            cmd.Parameters.Add("@Atencion", SqlDbType.NVarChar, 10).Value = m.Atencion;
            cmd.Parameters.Add("@Adicionales", SqlDbType.NVarChar, 200).Value =
                m.ServiciosAdicionales.Count == 0 ? DBNull.Value : string.Join(", ", m.ServiciosAdicionales);
            cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = m.Fecha!.Value.Date;
            cmd.Parameters.Add("@Hora", SqlDbType.Time).Value = m.Hora!.Value;
            cmd.Parameters.AddWithValue("@Km", m.Kilometraje!.Value);
            cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value = m.Estado;
            cmd.Parameters.Add("@Obs", SqlDbType.NVarChar, 500).Value = (object?)m.Observaciones ?? DBNull.Value;
            return cmd;
        }

        private static Mantenimiento Mapear(SqlDataReader dr) => new()
        {
            Id = dr.GetInt32(0),
            IdVehiculo = dr.GetInt32(1),
            IdTipoMantenimiento = dr.GetInt32(2),
            Fecha = dr.GetDateTime(3),
            Hora = dr.GetTimeSpan(4),
            Kilometraje = dr.GetInt32(5),
            Estado = dr.GetString(6),
            Observaciones = dr.IsDBNull(7) ? null : dr.GetString(7),
            Placa = dr.GetString(8),
            TipoNombre = dr.GetString(9),
            ClienteNombre = dr.GetString(10),
            ClienteCorreo = dr.GetString(11),
            ClienteTelefono = dr.GetString(12),
            Atencion = dr.GetString(13),
            ServiciosAdicionales = dr.IsDBNull(14) ? [] : [.. dr.GetString(14).Split(", ")],
            Marca = dr.GetString(15),
            Modelo = dr.GetString(16)
        };
    }
}
