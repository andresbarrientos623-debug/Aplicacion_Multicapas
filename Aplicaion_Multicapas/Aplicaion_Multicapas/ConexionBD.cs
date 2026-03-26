using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;



namespace Aplicacion_Multicapas
{
    internal class ConexionBD
    {
        private string cadena = "Server=localhost\\SQLEXPRESS;Database=Data_Base_Aplicacion_Multicapas;Trusted_Connection=True;";

        public SqlConnection ObtenerConexion()
        {
            SqlConnection conexion = new SqlConnection(cadena);
            return conexion;
        }
    }
}
