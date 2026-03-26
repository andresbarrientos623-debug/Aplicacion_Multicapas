using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion_Multicapas
{
    internal class EmpleadoDatos
    {
        ConexionBD cn = new ConexionBD();

        public void Insertar(string nombre, string cargo, decimal salario)
        {
            SqlConnection conexion = cn.ObtenerConexion();
            conexion.Open();

            string query = "INSERT INTO TBLEMPLEADOS (Nombre, Cargo, Salario) VALUES (@nombre, @cargo, @salario)";

            SqlCommand cmd = new SqlCommand(query, conexion);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@cargo", cargo);
            cmd.Parameters.AddWithValue("@salario", salario);

            cmd.ExecuteNonQuery();

            conexion.Close();
        }
         public DataTable ListarEmpleados()
        {
            SqlConnection conexion = cn.ObtenerConexion();
            conexion.Open();

            string query = "SELECT * FROM TBLEMPLEADOS";

            SqlDataAdapter da = new SqlDataAdapter(query, conexion);
            DataTable dt = new DataTable();

            da.Fill(dt);
            conexion.Close();

            return dt;
        }
        public void Eliminar(int id)
        {
            SqlConnection conexion = cn.ObtenerConexion();
            conexion.Open();

            string query = "DELETE FROM TBLEMPLEADOS WHERE IdEmpleado=@id";

            SqlCommand cmd = new SqlCommand(query, conexion);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            conexion.Close();
        }

    }
}
