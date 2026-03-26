using Aplicacion_Multicapas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicaion_Multicapas
{
    internal class EmpleadosLN
    {
        EmpleadoDatos datos = new EmpleadoDatos();

        public void GuardarEmpleado(string nombre, string cargo, decimal salario)
        {
            datos.Insertar(nombre, cargo, salario);
        }
        public DataTable MostrarEmpleados()
        {
            return datos.ListarEmpleados();
        }
            public void EliminarEmpleado(int id)
        {
            datos.Eliminar(id);
        }
    
    }

}
