using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GimSirick
{
    public partial class frmIngreso : Form
    {
        public frmIngreso()
        {
            InitializeComponent();

            btnVerificar.Click += btnVerificar_Click;
            btnVolver.Click += btnVolver_Click;
        }

        private void btnVerificar_Click(object? sender, EventArgs e)
        {
            string dni = txtDNI.Text.Trim();
            if (dni == "")
            {
                MessageBox.Show("Ingresá el DNI del socio.");
                return;
            }

            lblResultado.Text = "";
            lblResultado.BackColor = Color.Transparent;
            lblDetalle.Text = "";

            try
            {
                using (MySqlConnection con = Conexion.Obtener())
                {
                    con.Open();

                    int idSocio;
                    string nombre;
                    object venceBase;

                    string sql = "SELECT IdSocio, Nombre, Apellido, FechaVencimiento " +
                                 "FROM Socios WHERE DNI = @dni";
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@dni", dni);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                lblResultado.Text = "SOCIO NO ENCONTRADO";
                                lblResultado.BackColor = Color.DimGray;
                                return;
                            }

                            idSocio = reader.GetInt32("IdSocio");
                            nombre = reader["Apellido"] + ", " + reader["Nombre"];
                            venceBase = reader["FechaVencimiento"];
                        }
                    }

                    if (venceBase == DBNull.Value)
                    {
                        lblResultado.Text = "SIN PAGOS REGISTRADOS";
                        lblResultado.BackColor = Color.FromArgb(160, 40, 40);
                        lblDetalle.Text = nombre;
                        return;
                    }

                    DateTime vence = Convert.ToDateTime(venceBase);
                    lblDetalle.Text = nombre + "  ·  Vence: " + vence.ToString("dd/MM/yyyy");

                    if (vence < DateTime.Today)
                    {
                        lblResultado.Text = "CUOTA VENCIDA";
                        lblResultado.BackColor = Color.FromArgb(160, 40, 40);
                        return;
                    }

                    string sqlIngreso = "INSERT INTO Ingresos (IdSocio, FechaHora) VALUES (@id, @fecha)";
                    using (MySqlCommand cmd = new MySqlCommand(sqlIngreso, con))
                    {
                        cmd.Parameters.AddWithValue("@id", idSocio);
                        cmd.Parameters.AddWithValue("@fecha", DateTime.Now);
                        cmd.ExecuteNonQuery();
                    }

                    lblResultado.Text = "CUOTA AL DÍA";
                    lblResultado.BackColor = Color.FromArgb(30, 130, 60);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                txtDNI.Clear();
                txtDNI.Focus();
            }
        }

        private void btnVolver_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void lblDetalle_Click(object sender, EventArgs e)
        {

        }
    }
}
