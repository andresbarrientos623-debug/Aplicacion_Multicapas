using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aplicaion_Multicapas

{
    
    public partial class FrmEmpleados : Form
    {
        public FrmEmpleados()
        {
            InitializeComponent();
        }
        public int IdEmpleado = 0;

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            EmpleadosLN obj = new EmpleadosLN();

            obj.GuardarEmpleado(
                txtNombre.Text,
                txtCargo.Text,
                Convert.ToDecimal(txtSalario.Text)
            );

            MessageBox.Show("Empleado guardado correctamente");
        }

    
    }
}
