using DistribuidoraInsumosAPI.Models;
using Microsoft.Data.Sqlite;
using System.Data;

namespace DistribuidoraInsumosAPI.Repositories
{
    public class PresupuestoRepository
    {
        private string cadenaConexion = "Data Source = Data/Tienda.db";

        public void CrearPresupuesto(Presupuesto presupuesto)
        {
            using var connection = new SqliteConnection(cadenaConexion);
            connection.Open();

            string query = "INSERT INTO Presupuestos (nombreDestinaatario,fechaCreacion) VALUES (@nombreDelDestinatario,@fechaDeCreacion)"; //id AI
            using var command = new SqliteCommand(query, connection);
            command.Parameters.Add(new SqliteParameter("@nombreDelDestinatario", presupuesto.nombreDestinatario));
            command.Parameters.Add(new SqliteParameter("@fechaDeCreacion", presupuesto.fechaCreacion));
            command.ExecuteNonQuery();
        }
        public List<Presupuesto> ListarPresupuestos()
        {
            using var connection = new SqliteConnection(cadenaConexion);
            connection.Open();

            string query = "SELECT * FROM Presupuestos";
            using var command = new SqliteCommand(query, connection);
            using SqliteDataReader reader = command.ExecuteReader();
            var presupuestos = MapearPresupuestos(reader);

            return presupuestos;
        }

        private List<Presupuesto> MapearPresupuestos(SqliteDataReader reader)
        {
            var presupuestos = new List<Presupuesto>();
            while (reader.Read())
            {
                var presupuesto = new Presupuesto
                {
                    idPresupuesto = (reader["idPresupuesto"]!= DBNull.Value)? Convert.ToInt32(reader["id"]):0,
                    nombreDestinatario = (reader["nombreDestinatario"] != DBNull.Value) ? reader["nombreDestinatario"].ToString(): string.Empty,
                    fechaCreacion = (reader["fechaCreacion"] != DBNull.Value)? Convert.ToDateTime(reader["fechaCreacion"]): DateTime.MinValue
                };
                presupuestos.Add(presupuesto);
            }
            return presupuestos;
        }
        public Presupuesto GetPresupuestoById(int idPresupuesto)
        {
            using var connection = new SqliteConnection(cadenaConexion);
            connection.Open();

            string query = "SELECT * FROM Presupuestos WHERE idPresupuesto = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.Add(new SqliteParameter("@id", idPresupuesto));

            using var reader = command.ExecuteReader(CommandBehavior.SingleRow);

            if (reader.Read())
            {
                return new Presupuesto
                {
                    idPresupuesto = (reader["idPresupuesto"]!= DBNull.Value)? Convert.ToInt32(reader["id"]):0,
                    nombreDestinatario = (reader["nombreDestinatario"] != DBNull.Value) ? reader["nombreDestinatario"].ToString(): string.Empty,
                    fechaCreacion = (reader["fechaCreacion"] != DBNull.Value)? Convert.ToDateTime(reader["fechaCreacion"]): DateTime.MinValue
                };
            }
            return null;
        }

        public void EliminarPresupuesto(int idPresupuesto)
        {
            using var connection = new SqliteConnection(cadenaConexion);
            connection.Open();

            string query = "DELETE FROM Productos WHERE idPresupuesto = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.Add(new SqliteParameter("@id", idPresupuesto));
            command.ExecuteNonQuery();
        }
    }
}