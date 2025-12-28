using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapaUbicaciones.DB
{
    public class ConexionDB
    {
        string cadena = "Data Source=localhost;Initial Catalog=MAPA;Integrated Security=True";
        public SqlConnection connection = new SqlConnection();

        public ConexionDB()
        {
            connection.ConnectionString = cadena;
        }

        public void abrir()
        {
            try
            {
                connection.Open();
                Console.WriteLine("Conexion exitosa");

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en la conexion: " + ex.Message);
            }
        }

        public void cerrar()
        {
            connection.Close();
        }
    }
}
