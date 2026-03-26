using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data.SqlClient;

namespace Aplicacion_Multicapas
{
    internal class SeguridadDatos
    {
        ConexionBD cn = new ConexionBD();

        public bool ValidarUsuario(string usuario, string clave)
        {
            SqlConnection conexion = cn.ObtenerConexion();
            conexion.Open();

            string query = "SELECT COUNT(*) FROM TBLSEGURIDAD WHERE Usuario=@usuario AND Clave=@clave";

            SqlCommand cmd = new SqlCommand(query, conexion);
            cmd.Parameters.AddWithValue("@usuario", usuario);
            cmd.Parameters.AddWithValue("@clave", clave);

            int resultado = (int)cmd.ExecuteScalar();

            conexion.Close();

            return resultado > 0;
        }
        public void InsertarUsuario(string usuario, string clave)
        {
            SqlConnection conexion = cn.ObtenerConexion();
            conexion.Open();

            string query = "INSERT INTO TBLSEGURIDAD (Usuario, Clave) VALUES (@usuario, @clave)";

            SqlCommand cmd = new SqlCommand(query, conexion);
            cmd.Parameters.AddWithValue("@usuario", usuario);
            cmd.Parameters.AddWithValue("@clave", clave);

            cmd.ExecuteNonQuery();
            conexion.Close();
        }
    }
}
