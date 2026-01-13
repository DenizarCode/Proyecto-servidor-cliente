using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidades;


namespace CapaDatos
{
    public class DatosCategoria
    {






        private string cadenaConexion;

        public DatosCategoria()
        {
            cadenaConexion = ConfigurationManager.ConnectionStrings["conexionBaseDeDatos"].ConnectionString;
        }


        // Metodo Agregar Tipo
        public void AgregarCategoria(ClsCategoriaVideojuegos categoria)
        {
            // Sentencia de ejecucion para SQL
            string sentencia = "INSERT INTO CategoriaVideojuego (Nombre ,Descripcion)   " +
                "VALUES  (@Nombre, @Descripcion )";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(sentencia, conexion))
            {
                // Identificadores de SQL al objeto entidad 
                comando.Parameters.AddWithValue("@Nombre", categoria.Nombre);
                comando.Parameters.AddWithValue("@Descripcion", categoria.Descripcion);

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    // Captura un error
                    throw new Exception("Error al agregar tipo de videojuego: " + ex.Message);
                }
            }
        }









        public List<ClsCategoriaVideojuegos> ObtenerCategoria()
        {
            List<ClsCategoriaVideojuegos> lista = new List<ClsCategoriaVideojuegos>(); // se crea una lista

            // Sentencia de ejecucion para SQL
            string sentencia = "SELECT Id, Nombre, Descripcion FROM CategoriaVideojuego";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(sentencia, conexion))
            {
                try
                {
                    conexion.Open();
                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new ClsCategoriaVideojuegos
                            {
                                // Identificadores de SQL al objeto entidad 
                                Id = Convert.ToInt32(reader["Id"]),
                                Nombre = reader["Nombre"].ToString(),
                                Descripcion = reader["Descripcion"].ToString()
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {

                    // Captura un error
                    throw new Exception("Error al obtener tipos de videojuegos: " + ex.Message);
                }
            }

            return lista;// retorna la lista de objetos entidad 
        }
    














        public void  BorrarCategoria(int Id)
        {

            // Sentencia de ejecucion para SQL
            string sentencia = "DELETE FROM CategoriaVideojuego    WHERE CategoriaVideojuego.Id = @ID ";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(sentencia, conexion))
            {

                comando.Parameters.AddWithValue("@ID", Id);


                try
                {
                    conexion.Open();
                    using (SqlDataReader reader = comando.ExecuteReader())
                    {

                    }
                }
                catch (SqlException ex)
                {

                    // Captura un error
                    throw new Exception("Error al borrar tipos de videojuegos: " + ex.Message);
                }
            }

        }


        

























        public void EditarCategoria(ClsCategoriaVideojuegos categoria, int ID)
        {
            // Sentencia de ejecucion para SQL
            string sentencia = "UPDATE CategoriaVideojuego\r\n   SET Nombre = @Nombre\r\n      ,Descripcion = @Descripcion\r\n WHERE CategoriaVideojuego.Id = @ID\r\n";

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(sentencia, conexion))
            {
                // Identificadores de SQL al objeto entidad 
                comando.Parameters.AddWithValue("@ID", ID);
                comando.Parameters.AddWithValue("@Nombre", categoria.Nombre);
                comando.Parameters.AddWithValue("@Descripcion", categoria.Descripcion);

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    // Captura un error
                    throw new Exception("Error al agregar tipo de videojuego: " + ex.Message);
                }
            }
        }





        public bool ClienteExiste(string nombre)
        {
            bool existe = false;

            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                string query = "SELECT COUNT(*) FROM CategoriaVideojuego WHERE Nombre = @Nombre";

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Nombre", nombre);

                    conexion.Open();
                    int cantidad = (int)comando.ExecuteScalar();
                    existe = cantidad > 0;
                }
            }

            return existe;
        }















    }
}
