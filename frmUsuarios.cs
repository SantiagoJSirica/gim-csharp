using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GimSirick
{
    public partial class frmUsuarios : Form
    {
        private int idUsuario = 0;

        public frmUsuarios()
        {
            InitializeComponent();

            this.Load += frmUsuarios_Load;
            dgvUsuarios.CellClick += dgvUsuarios_CellClick;
            btnNuevo.Click += btnNuevo_Click;
            btnGuardar.Click += btnGuardar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnVolver.Click += btnVolver_Click;
        }

        private void frmUsuarios_Load(object? sender, EventArgs e)
        {
            dgvUsuarios.EnableHeadersVisualStyles = false;
            dgvUsuarios.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvUsuarios.DefaultCellStyle.ForeColor = Color.White;
            dgvUsuarios.DefaultCellStyle.SelectionBackColor = Color.FromArgb(31, 111, 178);
            dgvUsuarios.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvUsuarios.RowsDefaultCellStyle.ForeColor = Color.White;
            dgvUsuarios.RowsDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvUsuarios.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;
            dgvUsuarios.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsuarios.GridColor = Color.FromArgb(70, 70, 70);

            cmbRol.Items.Clear();
            cmbRol.Items.Add("Admin");
            cmbRol.Items.Add("Recepcionista");

            CargarUsuarios();
            LimpiarCampos();
        }

        private void CargarUsuarios()
        {
            try
            {
                using (MySqlConnection con = Conexion.Obtener())
                {
                    con.Open();
                    string sql = "SELECT IdUsuario, NombreUsuario AS Usuario, Rol " +
                                 "FROM Usuarios ORDER BY NombreUsuario";
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        DataTable tabla = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(tabla);
                        dgvUsuarios.DataSource = tabla;
                        dgvUsuarios.Columns["IdUsuario"].Visible = false;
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
            idUsuario = 0;
            txtUsuario.Clear();
            txtContrasena.Clear();
            cmbRol.SelectedItem = "Recepcionista";
            lblAyudaContrasena.Visible = false;
            dgvUsuarios.ClearSelection();
            txtUsuario.Focus();
        }

        private void dgvUsuarios_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];
            idUsuario = Convert.ToInt32(fila.Cells["IdUsuario"].Value);
            txtUsuario.Text = fila.Cells["Usuario"].Value.ToString();
            cmbRol.SelectedItem = fila.Cells["Rol"].Value.ToString();
            txtContrasena.Clear();
            lblAyudaContrasena.Visible = true;
        }

        private void btnNuevo_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;
            string? rol = cmbRol.SelectedItem?.ToString();

            if (usuario == "")
            {
                MessageBox.Show("Ingresá el nombre de usuario.");
                return;
            }

            if (rol == null)
            {
                MessageBox.Show("Elegí un rol.");
                return;
            }

            if (idUsuario == 0 && contrasena == "")
            {
                MessageBox.Show("La contraseña es obligatoria para un usuario nuevo.");
                return;
            }

            if (contrasena != "" && contrasena.Length < 6)
            {
                MessageBox.Show("La contraseña debe tener al menos 6 caracteres.");
                return;
            }

            if (idUsuario == Sesion.IdUsuario && rol != "Admin")
            {
                MessageBox.Show("No podés quitarte tu propio rol de administrador.");
                return;
            }

            string sql;
            if (idUsuario == 0)
            {
                sql = "INSERT INTO Usuarios (NombreUsuario, Contrasena, Rol) " +
                      "VALUES (@usuario, @contrasena, @rol)";
            }
            else if (contrasena == "")
            {
                sql = "UPDATE Usuarios SET NombreUsuario = @usuario, Rol = @rol " +
                      "WHERE IdUsuario = @id";
            }
            else
            {
                sql = "UPDATE Usuarios SET NombreUsuario = @usuario, Rol = @rol, " +
                      "Contrasena = @contrasena WHERE IdUsuario = @id";
            }

            try
            {
                using (MySqlConnection con = Conexion.Obtener())
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@usuario", usuario);
                        cmd.Parameters.AddWithValue("@rol", rol);
                        cmd.Parameters.AddWithValue("@contrasena", Seguridad.Hashear(contrasena));
                        cmd.Parameters.AddWithValue("@id", idUsuario);
                        cmd.ExecuteNonQuery();
                    }
                }

                if (idUsuario == Sesion.IdUsuario)
                {
                    Sesion.NombreUsuario = usuario;
                }

                MessageBox.Show(idUsuario == 0 ? "Usuario creado." : "Usuario actualizado.");
                CargarUsuarios();
                LimpiarCampos();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Ya existe un usuario con ese nombre.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (idUsuario == 0)
            {
                MessageBox.Show("Seleccioná un usuario de la lista.");
                return;
            }

            if (idUsuario == Sesion.IdUsuario)
            {
                MessageBox.Show("No podés eliminar tu propio usuario.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Eliminar al usuario " + txtUsuario.Text + "?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection con = Conexion.Obtener())
                {
                    con.Open();
                    string sql = "DELETE FROM Usuarios WHERE IdUsuario = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", idUsuario);
                        cmd.ExecuteNonQuery();
                    }
                }
                CargarUsuarios();
                LimpiarCampos();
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

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
