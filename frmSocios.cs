using System;
using MySql.Data.MySqlClient;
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
    public partial class frmSocios : Form
    {
        public frmSocios()
        {
            InitializeComponent();
        }
        private void CargarSocios(string filtro = "")
        {
            try
            {
                using (MySqlConnection con = Conexion.Obtener())
                {
                    con.Open();
                    string sql = "SELECT s.IdSocio, s.DNI, s.Apellido, s.Nombre, s.Telefono, " +
                                 "p.Nombre AS Plan, s.FechaVencimiento AS Vence " +
                                 "FROM Socios s JOIN Planes p ON s.IdPlan = p.IdPlan " +
                                 "WHERE s.DNI LIKE @filtro OR s.Apellido LIKE @filtro " +
                                 "ORDER BY s.Apellido";

                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                        DataTable tabla = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(tabla);
                        dgvSocios.DataSource = tabla;
                        dgvSocios.Columns["IdSocio"].Visible = false;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmSocios_Load(object sender, EventArgs e)
        {
            dgvSocios.RowsDefaultCellStyle.ForeColor = Color.White;
            dgvSocios.RowsDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvSocios.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;
            dgvSocios.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvSocios.ColumnHeadersVisible = true;
            CargarSocios();
            btnEliminar.Visible = Sesion.Rol == "Admin";
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.Trim();
            if (texto == "Buscar por DNI o apellido.")
            {
                texto = "";
            }
            CargarSocios(texto);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (Sesion.Rol != "Admin")
            {
                MessageBox.Show("Solo el administrador puede eliminar socios.");
                return;
            }

            if (dgvSocios.CurrentRow == null)
            {
                MessageBox.Show("Seleccioná un socio de la lista.");
                return;
            }

            int idSocio = Convert.ToInt32(dgvSocios.CurrentRow.Cells["IdSocio"].Value);
            string nombre = dgvSocios.CurrentRow.Cells["Apellido"].Value + ", " +
                            dgvSocios.CurrentRow.Cells["Nombre"].Value;

            DialogResult respuesta = MessageBox.Show(
                "¿Eliminar a " + nombre + "?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection con = Conexion.Obtener())
                {
                    con.Open();
                    string sql = "DELETE FROM Socios WHERE IdSocio = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", idSocio);
                        cmd.ExecuteNonQuery();
                    }
                }
                CargarSocios();
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("No se puede eliminar: el socio tiene pagos o ingresos registrados.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void bntNuevo_Click(object sender, EventArgs e)
        {
            frmSocioDetalle ficha = new frmSocioDetalle();
            if (ficha.ShowDialog() == DialogResult.OK)
            {
                CargarSocios();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvSocios.CurrentRow == null)
            {
                MessageBox.Show("Seleccioná un socio de la lista.");
                return;
            }

            int idSocio = Convert.ToInt32(dgvSocios.CurrentRow.Cells["IdSocio"].Value);
            frmSocioDetalle ficha = new frmSocioDetalle(idSocio);
            if (ficha.ShowDialog() == DialogResult.OK)
            {
                CargarSocios();
            }
        }
    }
}
