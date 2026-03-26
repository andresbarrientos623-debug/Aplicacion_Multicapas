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
    public partial class FrmListaEmpleados : Form
    {
        public FrmListaEmpleados()
        {
            InitializeComponent();
        }

        private void FrmListaEmpleados_Load(object sender, EventArgs e)
        {
            CargarEmpleados();
        }
        private void CargarEmpleados()
        {
            EmpleadosLN obj = new EmpleadosLN();
            dgvEmpleados.DataSource = obj.MostrarEmpleados();

            dgvEmpleados.Columns["IdEmpleado"].HeaderText = "ID";
            dgvEmpleados.Columns["Nombre"].HeaderText = "Nombre";
            dgvEmpleados.Columns["Cargo"].HeaderText = "Cargo";
            dgvEmpleados.Columns["Salario"].HeaderText = "Salario";
        }
        private void dgvEmpleados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FrmEmpleados frm = new FrmEmpleados();
            frm.ShowDialog();

            CargarEmpleados();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un empleado");
                return;
            }

            int id = Convert.ToInt32(dgvEmpleados.CurrentRow.Cells["IdEmpleado"].Value);

            EmpleadosLN obj = new EmpleadosLN();
            obj.EliminarEmpleado(id);

            MessageBox.Show("Empleado eliminado");

            CargarEmpleados();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un empleado");
                return;
            }

            FrmEmpleados frm = new FrmEmpleados();

            frm.IdEmpleado = Convert.ToInt32(dgvEmpleados.CurrentRow.Cells["IdEmpleado"].Value);
            frm.txtNombre.Text = dgvEmpleados.CurrentRow.Cells["Nombre"].Value.ToString();
            frm.txtCargo.Text = dgvEmpleados.CurrentRow.Cells["Cargo"].Value.ToString();
            frm.txtSalario.Text = dgvEmpleados.CurrentRow.Cells["Salario"].Value.ToString();

            frm.ShowDialog();

            CargarEmpleados();
        }

        private void btnSeguridad_Click(object sender, EventArgs e)
        {
            FrmSeguridad frm = new FrmSeguridad();
            frm.ShowDialog();
        }
    }
}
