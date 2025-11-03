using DistribuidoraInsumosAPI.Models;
using Microsoft.Data.Sqlite;

namespace DistribuidoraInsumosAPI.Repositories
{
    public class ProductoRepositorio
    {
        private string cadenaConexion = "Data Source = Data/Tienda.db";

        public void CrearProducto(Producto producto) //recibe un objeto Producto
        {

            using var connection = new SqliteConnection(cadenaConexion);
            connection.Open();

            string query = "INSERT INTO Productos (idProducto,descripcion,precio) VALUES (@id,@descripcion,@precio)";
            var command = new SqliteCommand(query, connection);
            command.Parameters.Add(new SqliteParameter("@id", producto.id)); // hace falta? autoincremental?
            command.Parameters.Add(new SqliteParameter("@descripcion", producto.descripcion));
            command.Parameters.Add(new SqliteParameter("@precio", producto.precio));
            command.ExecuteNonQuery();

            connection.Close();
        }

        public void ActualziarProducto(int idProducto, Producto productoModificado) //recibe id y objeto producto
        {
            using var connection = new SqliteConnection(cadenaConexion);
            connection.Open();

            string query = "UPDATE Productos SET descripcion = @descripcion, precio = @precio WHERE idProducto = @id";
            var command = new SqliteCommand(query, connection);
            command.Parameters.Add(new SqliteParameter("@id", idProducto));
            command.Parameters.Add(new SqliteParameter("@descripcion", productoModificado.descripcion));
            command.Parameters.Add(new SqliteParameter("@precio", productoModificado.precio));
            command.ExecuteNonQuery();

            connection.Close();
        }

        public List<Producto> ListarProductos() //devuelve uhn lsit de productos REGISTRADOS
        {
            using var connection = new SqliteConnection(cadenaConexion);
            connection.Open();

            string query = "SELECT * FROM Productos";
            var command = new SqliteCommand(query, connection);
            var lector = command.ExecuteReader();

            var productos = MapearProductos(lector);

            connection.Close();

            return productos; // tendra prods o lista vacia

        }
        
        private List<Producto> MapearProductos(Reader lector)
        {
            var productos = new List<Producto>;
            while (lector.Read())
            {
                var producto = new Producto
                {
                    id = ConvertToInt32(lector["id"]);
                    descripcion = lector["descripcion"].ToString();
                    precio = ConvertTo32(lector["precio"]);
                };
                productos.Add(producto);
            }
            return productos;
        }
        /*
        ● Obtener detalles de un Productos por su ID. (recibe un Id y devuelve un 
        Producto) 
        ● Eliminar un Producto por ID
        */
    }
}