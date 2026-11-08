using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GimSirick
{
    public partial class frmMenu : Form
    {

        public bool CerroSesion { get; private set; }

        public frmMenu()
        {
            InitializeComponent();
        }

        private void btnSocios_Click(object sender, EventArgs e)
        {
            frmSocios socios = new frmSocios();
            socios.ShowDialog();
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            lblUsuario.Text = "Usuario: " + Sesion.NombreUsuario + "  ·  Rol: " + Sesion.Rol;

            bool esAdmin = Sesion.Rol == "Admin";

            btnPlanes.Visible = esAdmin;
            btnUsuarios.Visible = esAdmin;
            btnReportes.Visible = esAdmin;
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Sesion.IdUsuario = 0;
            Sesion.NombreUsuario = null;
            Sesion.Rol = null;

            CerroSesion = true;
            this.Close();
        }

        private void btnPagos_Click(object sender, EventArgs e)
        {
            frmPagos pagos = new frmPagos();
            pagos.ShowDialog();
        }

        private void btnIngreso_Click(object sender, EventArgs e)
        {
            frmIngreso ingreso = new frmIngreso();
            ingreso.ShowDialog();
        }

        private void btnPlanes_Click(object sender, EventArgs e)
        {
            frmPlanes planes = new frmPlanes();
            planes.ShowDialog();
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            frmUsuarios usuarios = new frmUsuarios();
            usuarios.ShowDialog();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            frmReportes reportes = new frmReportes();
            reportes.ShowDialog();
        }
    }
}
