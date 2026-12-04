using Microsoft.Data.SqlClient;
using TallerAutomotrizAD02.Models;

namespace TallerAutomotrizAD02.Data
{
    // Capa de datos: catálogos que alimentan los combobox.
    public class CatalogoRepository(IConfiguration config)
    {
        private readonly string _cs = config.GetConnectionString("TallerDb")!;

        public List<Vehiculo> ListarVehiculos()
        {
            var lista = new List<Vehiculo>();
            using var cn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje FROM Vehiculos ORDER BY Placa", cn);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
                lista.Add(new Vehiculo
                {
                    Id = dr.GetInt32(0),
                    Placa = dr.GetString(1),
                    Marca = dr.GetString(2),
                    Modelo = dr.GetString(3),
                    Anio = dr.GetInt32(4),
                    Kilometraje = dr.GetInt32(5)
                });
            return lista;
        }

        public List<TipoMantenimiento> ListarTipos()
        {
            var lista = new List<TipoMantenimiento>();
            using var cn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("SELECT Id, Nombre, Descripcion FROM TiposMantenimiento ORDER BY Nombre", cn);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
                lista.Add(new TipoMantenimiento
                {
                    Id = dr.GetInt32(0),
                    Nombre = dr.GetString(1),
                    Descripcion = dr.IsDBNull(2) ? null : dr.GetString(2)
                });
            return lista;
        }

        public bool ExisteVehiculo(int id) => Existe("SELECT COUNT(1) FROM Vehiculos WHERE Id = @Id", id);

        public bool ExisteTipo(int id) => Existe("SELECT COUNT(1) FROM TiposMantenimiento WHERE Id = @Id", id);

        private bool Existe(string sql, int id)
        {
            using var cn = new SqlConnection(_cs);
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@Id", id);
            cn.Open();
            return (int)cmd.ExecuteScalar() > 0;
        }
    }
}
