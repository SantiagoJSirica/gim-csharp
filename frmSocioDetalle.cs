using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace GimSirick
{
    public partial class frmSocioDetalle : Form
    {
        private int idSocio;

        public frmSocioDetalle(int idSocio = 0)
        {
            InitializeComponent();
            this.idSocio = idSocio;

            this.Load += frmSocioDetalle_Load;
            btnGuardar.Click += btnGuardar_Click;
            btnCancelar.Click += btnCancelar_Click;
        }
        private void label1_Click(object? sender, EventArgs e)
        {

        }

        private void frmSocioDetalle_Load(object? sender, EventArgs e)
        {
            try
            {
                CargarPlanes();
                if (idSocio != 0)
                {
                    lblTitulo.Text = "Editar socio";
                    CargarDatosSocio();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void CargarPlanes()
        {
            using (MySqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "SELECT IdPlan, Nombre FROM Planes ORDER BY Nombre";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    DataTable tabla = new DataTable();
                    new MySqlDataAdapter(cmd).Fill(tabla);
                    cmbPlan.DataSource = tabla;
                    cmbPlan.DisplayMember = "Nombre";
                    cmbPlan.ValueMember = "IdPlan";
                }
            }
        }

        private void CargarDatosSocio()
        {
            using (MySqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "SELECT Nombre, Apellido, DNI, Telefono, IdPlan " +
                             "FROM Socios WHERE IdSocio = @id";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", idSocio);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtNombre.Text = reader["Nombre"].ToString();
                            txtApellido.Text = reader["Apellido"].ToString();
                            txtDNI.Text = reader["DNI"].ToString();
                            txtTelefono.Text = reader["Telefono"].ToString();
                            cmbPlan.SelectedValue = reader.GetInt32("IdPlan");
                        }
                    }
                }
            }
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();
            string dni = txtDNI.Text.Trim();
            string telefono = txtTelefono.Text.Trim();

            if (nombre == "" || apellido == "" || dni == "")
            {
                MessageBox.Show("Nombre, apellido y DNI son obligatorios.");
                return;
            }

            if (!dni.All(char.IsDigit))
            {
                MessageBox.Show("El DNI solo puede tener números.");
                return;
            }

            string sql;
            if (idSocio == 0)
            {
                sql = "INSERT INTO Socios (Nombre, Apellido, DNI, Telefono, IdPlan) " +
                      "VALUES (@nombre, @apellido, @dni, @telefono, @plan)";
            }
            else
            {
                sql = "UPDATE Socios SET Nombre = @nombre, Apellido = @apellido, DNI = @dni, " +
                      "Telefono = @telefono, IdPlan = @plan WHERE IdSocio = @id";
            }

            try
            {
                using (MySqlConnection con = Conexion.Obtener())
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@apellido", apellido);
                        cmd.Parameters.AddWithValue("@dni", dni);
                        cmd.Parameters.AddWithValue("@telefono", telefono);
                        cmd.Parameters.AddWithValue("@plan", cmbPlan.SelectedValue);
                        cmd.Parameters.AddWithValue("@id", idSocio);
                        cmd.ExecuteNonQuery();
                    }
                }
                this.DialogResult = DialogResult.OK;
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Ya existe un socio con ese DNI.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
