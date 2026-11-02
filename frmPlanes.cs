using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;
using System.Windows.Forms;

namespace GimSirick
{
    public partial class frmPlanes : Form
    {
        private int idPlan = 0;

        public frmPlanes()
        {
            InitializeComponent();

            this.Load += frmPlanes_Load;
            dgvPlanes.CellClick += dgvPlanes_CellClick;
            btnNuevo.Click += btnNuevo_Click;
            btnGuardar.Click += btnGuardar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnVolver.Click += btnVolver_Click;
        }

        private void frmPlanes_Load(object? sender, EventArgs e)
        {
            dgvPlanes.EnableHeadersVisualStyles = false;
            dgvPlanes.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvPlanes.DefaultCellStyle.ForeColor = Color.White;
            dgvPlanes.DefaultCellStyle.SelectionBackColor = Color.FromArgb(31, 111, 178);
            dgvPlanes.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvPlanes.RowsDefaultCellStyle.ForeColor = Color.White;
            dgvPlanes.RowsDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvPlanes.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;
            dgvPlanes.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvPlanes.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvPlanes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPlanes.GridColor = Color.FromArgb(70, 70, 70);

            CargarPlanes();
            LimpiarCampos();
        }

        private void CargarPlanes()
        {
            try
            {
                using (MySqlConnection con = Conexion.Obtener())
                {
                    con.Open();
                    string sql = "SELECT IdPlan, Nombre, Precio, DuracionDias AS Dias " +
                                 "FROM Planes ORDER BY Precio";
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        DataTable tabla = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(tabla);
                        dgvPlanes.DataSource = tabla;
                        dgvPlanes.Columns["IdPlan"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            idPlan = 0;
            txtNombre.Clear();
            txtPrecio.Clear();
            numDuracion.Value = 30;
            dgvPlanes.ClearSelection();
            txtNombre.Focus();
        }

        private void dgvPlanes_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvPlanes.Rows[e.RowIndex];
            idPlan = Convert.ToInt32(fila.Cells["IdPlan"].Value);
            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            txtPrecio.Text = Convert.ToDecimal(fila.Cells["Precio"].Value).ToString("0.##");
            numDuracion.Value = Convert.ToInt32(fila.Cells["Dias"].Value);
        }

        private void btnNuevo_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            if (nombre == "")
            {
                MessageBox.Show("Ingresá el nombre del plan.");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text.Trim(), out decimal precio) || precio <= 0)
            {
                MessageBox.Show("Ingresá un precio válido, solo números (por ejemplo 25000).");
                return;
            }

            int dias = (int)numDuracion.Value;

            string sql;
            if (idPlan == 0)
            {
                sql = "INSERT INTO Planes (Nombre, Precio, DuracionDias) " +
                      "VALUES (@nombre, @precio, @dias)";
            }
            else
            {
                sql = "UPDATE Planes SET Nombre = @nombre, Precio = @precio, " +
                      "DuracionDias = @dias WHERE IdPlan = @id";
            }

            try
            {
                using (MySqlConnection con = Conexion.Obtener())
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@precio", precio);
                        cmd.Parameters.AddWithValue("@dias", dias);
                        cmd.Parameters.AddWithValue("@id", idPlan);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show(idPlan == 0 ? "Plan creado." : "Plan actualizado.");
                CargarPlanes();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (idPlan == 0)
            {
                MessageBox.Show("Seleccioná un plan de la lista.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Eliminar el plan " + txtNombre.Text + "?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection con = Conexion.Obtener())
                {
                    con.Open();
                    string sql = "DELETE FROM Planes WHERE IdPlan = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", idPlan);
                        cmd.ExecuteNonQuery();
                    }
                }
                CargarPlanes();
                LimpiarCampos();
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("No se puede eliminar: hay socios con este plan.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnVolver_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
