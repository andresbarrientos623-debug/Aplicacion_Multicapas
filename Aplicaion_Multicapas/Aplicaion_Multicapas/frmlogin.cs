using Aplicacion_Multicapas;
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
    public partial class logins : Form
    {
        public logins()
        {
            InitializeComponent();
        }

     

        private void logins_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            SeguridadLN obj = new SeguridadLN();

            bool acceso = obj.Login(txtUsuario.Text, txtContraseña.Text);

            if (acceso)
            {
                MessageBox.Show("Bienvenido");

                FrmListaEmpleados frm = new FrmListaEmpleados();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }
        }
    }
}
