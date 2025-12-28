using MapaUbicaciones.DB.entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapaUbicaciones.DB
{
    public class CRUD
    {
        ConexionDB cn = new ConexionDB();
        public List<UbicacionVM> GetUbicaciones()
        {
            List<UbicacionVM> ubicaciones = new List<UbicacionVM>();
            string query = @"SELECT u.IdUbicaciones, u.Latitud, u.Longitud, u.Descripcion, c.Nombre 
                     FROM Ubicaciones u 
                     INNER JOIN Categorias c ON u.IdCategoria = c.IdCategoria";
            SqlCommand cmd = new SqlCommand(query, cn.connection);
            cn.abrir();
            SqlDataReader reader = cmd.ExecuteReader(); //Aqui se empieza a ejecutar el query
            while (reader.Read())
            {
                UbicacionVM u = new UbicacionVM
                {
                    IdUbicaciones = reader.GetInt32(0),
                    Latitud = reader.GetDouble(1),
                    Longitud = reader.GetDouble(2),
                    Descripcion = reader.GetString(3),
                    NombreCategoria = reader.GetString(4)
                };
                ubicaciones.Add(u);
            }
            reader.Close();
            cn.cerrar();



            return ubicaciones;
        }
        public List<Categorias> GetCategorias()
        {
            List<Categorias> categorias = new List<Categorias>();
            string query = "SELECT IdCategoria, Nombre FROM Categorias";
            SqlCommand cmd = new SqlCommand(query, cn.connection);
            cn.abrir();
            SqlDataReader reader = cmd.ExecuteReader(); //Aqui se empieza a ejecutar el query
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string nom = reader.GetString(1);
                Categorias u = new Categorias(id, nom);
                categorias.Add(u);
            }
            reader.Close();
            cn.cerrar();
            return categorias;
        }
        public void InsertUbicacion(Ubicaciones u)
        {
            string query = "INSERT INTO Ubicaciones (Latitud, Longitud, Descripcion, IdCategoria) " + 
                "VALUES (@latitud, @longitud, @descripcion, @idcategoria)";
            SqlCommand cmd = new SqlCommand(query, cn.connection);
            cmd.Parameters.AddWithValue("@latitud", u.Latitud);
            cmd.Parameters.AddWithValue("@longitud", u.Longitud);
            cmd.Parameters.AddWithValue("@descripcion", u.Descripcion);
            cmd.Parameters.AddWithValue("@idcategoria", u.IdCategoria);
            cn.abrir();
            cmd.ExecuteNonQuery();
            cn.cerrar();
        }

        public void InsertCategoria(Categorias c)
        {
            string query = "INSERT INTO Categorias (Nombre) " +
                "VALUES (@nombre)";
            SqlCommand cmd = new SqlCommand(query, cn.connection);
            cmd.Parameters.AddWithValue("@nombre", c.Nombre);
            cn.abrir();
            cmd.ExecuteNonQuery();
            cn.cerrar();
        }
        
        public void UpdateUbicacion(Ubicaciones u)
        {
            string query = "UPDATE Ubicaciones SET Latitud = @latitud, Longitud = @longitud, Descripcion = @descripcion, IdCategoria = @idcategoria " +
                "WHERE IdUbicaciones = @idubicaciones";
            SqlCommand cmd = new SqlCommand(query, cn.connection);
            cmd.Parameters.AddWithValue("@latitud", u.Latitud);
            cmd.Parameters.AddWithValue("@longitud", u.Longitud);
            cmd.Parameters.AddWithValue("@descripcion", u.Descripcion);
            cmd.Parameters.AddWithValue("@idcategoria", u.IdCategoria);
            cmd.Parameters.AddWithValue("@idubicaciones", u.IdUbicaciones);
            cn.abrir();
            cmd.ExecuteNonQuery();
            cn.cerrar();
        }
        public void DeleteUbicacion(int idUbicacion)
        {
            string query = "DELETE FROM Ubicaciones WHERE IdUbicaciones = @idubicaciones";
            SqlCommand cmd = new SqlCommand(query, cn.connection);
            cmd.Parameters.AddWithValue("@idubicaciones", idUbicacion);
            cn.abrir();
            cmd.ExecuteNonQuery();
            cn.cerrar();
        }
    }
}
