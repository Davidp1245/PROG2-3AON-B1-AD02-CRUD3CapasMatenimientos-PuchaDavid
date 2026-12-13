using Microsoft.Data.SqlClient;
using PROG2_3AON_B1_AD02_CRUD3CapasMatenimientos_PuchaDavid.Models;

namespace PROG2_3AON_B1_AD02_CRUD3CapasMatenimientos_PuchaDavid.Repositorios
{
    public class MantenimientoRepositorio
    {
        private readonly string _cadenaConexion;

        public MantenimientoRepositorio(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("CadenaSQL")!;
        }

        public List<Vehiculo> ObtenerVehiculos()
        {
            var lista = new List<Vehiculo>();
            using var con = new SqlConnection(_cadenaConexion);
            var cmd = new SqlCommand("SELECT Id, Placa, Marca, Modelo FROM Vehiculos ORDER BY Placa", con);
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Vehiculo
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Placa = dr["Placa"].ToString()!,
                    Marca = dr["Marca"].ToString()!,
                    Modelo = dr["Modelo"].ToString()!
                });
            }
            return lista;
        }

        public List<TipoMantenimiento> ObtenerTiposMantenimiento()
        {
            var lista = new List<TipoMantenimiento>();
            using var con = new SqlConnection(_cadenaConexion);
            var cmd = new SqlCommand("SELECT Id, Nombre FROM TiposMantenimiento ORDER BY Nombre", con);
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new TipoMantenimiento
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Nombre = dr["Nombre"].ToString()!
                });
            }
            return lista;
        }

        public bool ExisteVehiculo(int idVehiculo)
        {
            using var con = new SqlConnection(_cadenaConexion);
            var cmd = new SqlCommand("SELECT COUNT(1) FROM Vehiculos WHERE Id = @Id", con);
            cmd.Parameters.AddWithValue("@Id", idVehiculo);
            con.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool ExisteTipoMantenimiento(int idTipo)
        {
            using var con = new SqlConnection(_cadenaConexion);
            var cmd = new SqlCommand("SELECT COUNT(1) FROM TiposMantenimiento WHERE Id = @Id", con);
            cmd.Parameters.AddWithValue("@Id", idTipo);
            con.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public List<Mantenimiento> Listar()
        {
            var lista = new List<Mantenimiento>();
            using var con = new SqlConnection(_cadenaConexion);
            string sql = @"SELECT m.Id, m.IdVehiculo, v.Placa AS PlacaVehiculo,
                                  m.IdTipoMantenimiento, t.Nombre AS NombreTipo,
                                  m.Fecha, m.Hora, m.Kilometraje, m.Estado, m.Observaciones
                           FROM Mantenimientos m
                           INNER JOIN Vehiculos v ON m.IdVehiculo = v.Id
                           INNER JOIN TiposMantenimiento t ON m.IdTipoMantenimiento = t.Id
                           ORDER BY m.Id DESC";
            var cmd = new SqlCommand(sql, con);
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Mantenimiento
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    IdVehiculo = Convert.ToInt32(dr["IdVehiculo"]),
                    PlacaVehiculo = dr["PlacaVehiculo"].ToString(),
                    IdTipoMantenimiento = Convert.ToInt32(dr["IdTipoMantenimiento"]),
                    NombreTipoMantenimiento = dr["NombreTipo"].ToString(),
                    Fecha = Convert.ToDateTime(dr["Fecha"]),
                    Hora = (TimeSpan)dr["Hora"],
                    Kilometraje = Convert.ToInt32(dr["Kilometraje"]),
                    Estado = dr["Estado"].ToString()!,
                    Observaciones = dr["Observaciones"] == DBNull.Value ? "" : dr["Observaciones"].ToString()
                });
            }
            return lista;
        }

        public Mantenimiento? ObtenerPorId(int id)
        {
            using var con = new SqlConnection(_cadenaConexion);
            var cmd = new SqlCommand("SELECT * FROM Mantenimientos WHERE Id = @Id", con);
            cmd.Parameters.AddWithValue("@Id", id);
            con.Open();
            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new Mantenimiento
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    IdVehiculo = Convert.ToInt32(dr["IdVehiculo"]),
                    IdTipoMantenimiento = Convert.ToInt32(dr["IdTipoMantenimiento"]),
                    Fecha = Convert.ToDateTime(dr["Fecha"]),
                    Hora = (TimeSpan)dr["Hora"],
                    Kilometraje = Convert.ToInt32(dr["Kilometraje"]),
                    Estado = dr["Estado"].ToString()!,
                    Observaciones = dr["Observaciones"] == DBNull.Value ? "" : dr["Observaciones"].ToString()
                };
            }
            return null;
        }

        public void Crear(Mantenimiento m)
        {
            using var con = new SqlConnection(_cadenaConexion);
            string sql = @"INSERT INTO Mantenimientos (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
                           VALUES (@IdVehiculo, @IdTipoMantenimiento, @Fecha, @Hora, @Kilometraje, @Estado, @Observaciones)";
            var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdVehiculo", m.IdVehiculo);
            cmd.Parameters.AddWithValue("@IdTipoMantenimiento", m.IdTipoMantenimiento);
            cmd.Parameters.AddWithValue("@Fecha", m.Fecha.Date);
            cmd.Parameters.AddWithValue("@Hora", m.Hora);
            cmd.Parameters.AddWithValue("@Kilometraje", m.Kilometraje);
            cmd.Parameters.AddWithValue("@Estado", m.Estado);
            cmd.Parameters.AddWithValue("@Observaciones", string.IsNullOrWhiteSpace(m.Observaciones) ? DBNull.Value : m.Observaciones);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Editar(Mantenimiento m)
        {
            using var con = new SqlConnection(_cadenaConexion);
            string sql = @"UPDATE Mantenimientos
                           SET IdVehiculo = @IdVehiculo,
                               IdTipoMantenimiento = @IdTipoMantenimiento,
                               Fecha = @Fecha,
                               Hora = @Hora,
                               Kilometraje = @Kilometraje,
                               Estado = @Estado,
                               Observaciones = @Observaciones
                           WHERE Id = @Id";
            var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@Id", m.Id);
            cmd.Parameters.AddWithValue("@IdVehiculo", m.IdVehiculo);
            cmd.Parameters.AddWithValue("@IdTipoMantenimiento", m.IdTipoMantenimiento);
            cmd.Parameters.AddWithValue("@Fecha", m.Fecha.Date);
            cmd.Parameters.AddWithValue("@Hora", m.Hora);
            cmd.Parameters.AddWithValue("@Kilometraje", m.Kilometraje);
            cmd.Parameters.AddWithValue("@Estado", m.Estado);
            cmd.Parameters.AddWithValue("@Observaciones", string.IsNullOrWhiteSpace(m.Observaciones) ? DBNull.Value : m.Observaciones);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void CambiarEstado(int id, string nuevoEstado)
        {
            using var con = new SqlConnection(_cadenaConexion);
            var cmd = new SqlCommand("UPDATE Mantenimientos SET Estado = @Estado WHERE Id = @Id", con);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var con = new SqlConnection(_cadenaConexion);
            var cmd = new SqlCommand("DELETE FROM Mantenimientos WHERE Id = @Id", con);
            cmd.Parameters.AddWithValue("@Id", id);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}