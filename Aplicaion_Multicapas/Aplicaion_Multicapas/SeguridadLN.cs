using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion_Multicapas
{
    internal class SeguridadLN
    {
        SeguridadDatos datos = new SeguridadDatos();

        public bool Login(string usuario, string clave)
        {
            return datos.ValidarUsuario(usuario, clave);
        }
        public void GuardarUsuario(string usuario, string clave)
        {
            datos.InsertarUsuario(usuario, clave);
        }
    }
}
