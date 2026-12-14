using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;
using Ejercicio1.Excepciones;

namespace Ejercicio1
{
    internal class ProductosDB : DbConnection
    {
        public ProductosDB(string server, string database, string user, string password) :
            base(server, database, user, password){}

        public void InsertarProducto(string nombre, decimal precio, int stock)
        {
            string query = $"INSERT INTO Productos(Nombre, Precio, Stock) ";
            query += $"VALUES(@nombre, @precio, @stock)";

            Connect();

            try
            {
                using SqlCommand command = new SqlCommand(query, _connection);
                command.Parameters.AddWithValue("@nombre", nombre);
                command.Parameters.AddWithValue("@precio", precio);
                command.Parameters.AddWithValue("@stock", stock);

                command.ExecuteNonQuery();
            } finally
            {
                Close();
            }
        }

        public void BuscarPorPrecioMaximo(decimal maxPrecio)
        {
            string query = $"SELECT Id, Nombre, Precio, Stock ";
            query += "FROM Productos WHERE Precio<=@maxPrecio;";

            Connect();

            try
            {
                using SqlCommand command = new SqlCommand(query, _connection);
                command.Parameters.AddWithValue("@maxPrecio", maxPrecio);
                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int id = reader.GetInt16(0);
                    string nombre = reader.GetString(1);
                    decimal precio = reader.GetDecimal(2);
                    int stock = reader.GetInt32(3);

                    Console.WriteLine($"ID: {id}; NOMBRE: {nombre}; PRECIO: {precio}; STOCK: {stock}");
                }
            }
            finally
            {
                Close();
            }
        }

        public Producto? BuscarProducto(int productoId)
        {
            Connect();

            try
            {
                string query = "SELECT Id, Nombre, Precio, Stock FROM Productos WHERE Id=@id;";
                using SqlCommand command = new SqlCommand(query, _connection);
                command.Parameters.AddWithValue("@id", productoId);

                using SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    return new Producto()
                    {
                        Id = reader.GetInt16(0),
                        Nombre = reader.GetString(1),
                        Precio = reader.GetDecimal(2),
                        Stock = reader.GetInt32(3)
                    };
                }
            } finally
            {
                Close();
            }

            return null;
        }

        public void RegistrarVenta(int idProducto, int cantidad, decimal monto)
        {
            // Se verifica que el producto exista
            Producto? productoDeseado = BuscarProducto(idProducto);
            if (productoDeseado == null) throw new ProductNotExistException();

            // Se verifica que la cantidad deseada no supere el stock
            if (productoDeseado.Stock < cantidad) throw new LimitExceededException();

            Connect();
            using SqlTransaction transaction = _connection.BeginTransaction();

            try
            {
                using SqlCommand command1 = _connection.CreateCommand();
                command1.Transaction = transaction;
                string query = "INSERT INTO Ventas(ProductoId, Cantidad, Monto, Fecha) ";
                query += "VALUES(@productoId, @cantidad, @monto, GETDATE());";
                query += "SELECT SCOPE_IDENTITY();";
                command1.CommandText = query;
                command1.Parameters.AddWithValue("@productoId", idProducto);
                command1.Parameters.AddWithValue("@cantidad", cantidad);
                command1.Parameters.AddWithValue("@monto", monto);
                var idVenta = command1.ExecuteScalar();

                using SqlCommand command2 = _connection.CreateCommand();
                command2.Transaction = transaction;
                query = "UPDATE Productos SET Stock=Stock-@cantidad WHERE Id=@id";
                command2.CommandText = query;
                command2.Parameters.AddWithValue("@cantidad", cantidad);
                command2.Parameters.AddWithValue("@id", idProducto);
                command2.ExecuteNonQuery();

                transaction.Commit();
                Console.WriteLine($"Venta con ID={idVenta} realizada satisfactoriamente!");
            } catch
            {
                try
                {
                    transaction.Rollback();
                }
                catch {
                    
                }

                throw;
            }
            finally
            {
                Close();
            }
        }
    }
}
