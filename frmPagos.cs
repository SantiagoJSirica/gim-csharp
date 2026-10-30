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
    public partial class frmPagos : Form
    {
        private int idSocio = 0;
        private decimal monto;
        private DateTime nuevoVencimiento;

        public frmPagos()
        {
            InitializeComponent();

            this.Load += frmPagos_Load;
            btnBuscar.Click += btnBuscar_Click;
            btnRegistrar.Click += btnRegistrar_Click;
            btnVolver.Click += btnVolver_Click;
        }

        private void frmPagos_Load(object? sender, EventArgs e)
        {
            LimpiarDatos();
        }

        private void LimpiarDatos()
        {
            idSocio = 0;
            lblSocio.Text = "Socio: —";
            lblPlan.Text = "Plan: —";
            lblMonto.Text = "Monto: —";
            lblVencimiento.Text = "Vence: —";
            lblNuevoVencimiento.Text = "Nuevo vencimiento: —";
            lblVencimiento.ForeColor = Color.White;
            lblNuevoVencimiento.ForeColor = Color.White;
            btnRegistrar.Enabled = false;
        }

        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            string dni = txtDNI.Text.Trim();
            if (dni == "")
            {
                MessageBox.Show("Ingresá el DNI del socio.");
                return;
            }

            LimpiarDatos();

            try
            {
                using (MySqlConnection con = Conexion.Obtener())
                {
                    con.Open();
                    string sql = "SELECT s.IdSocio, s.Nombre, s.Apellido, s.FechaVencimiento, " +
                                 "p.Nombre AS Plan, p.Precio, p.DuracionDias " +
                                 "FROM Socios s JOIN Planes p ON s.IdPlan = p.IdPlan " +
                                 "WHERE s.DNI = @dni";

                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@dni", dni);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("No existe un socio con ese DNI.");
                                return;
                            }

                            idSocio = reader.GetInt32("IdSocio");
                            monto = reader.GetDecimal("Precio");
                            int dias = reader.GetInt32("DuracionDias");
                            DateTime hoy = DateTime.Today;
                            DateTime desde;

                            object venceBase = reader["FechaVencimiento"];
                            if (venceBase == DBNull.Value)
                            {
                                lblVencimiento.Text = "Vence: sin pagos registrados";
                                desde = hoy;
                            }
                            else
                            {
                                DateTime vence = Convert.ToDateTime(venceBase);
                                lblVencimiento.Text = "Vence: " + vence.ToString("dd/MM/yyyy");

                                if (vence < hoy)
                                {
                                    lblVencimiento.ForeColor = Color.Red;
                                    desde = hoy;
                                }
                                else
                                {
                                    lblVencimiento.ForeColor = Color.LightGreen;
                                    desde = vence;
                                }
                            }

                            nuevoVencimiento = desde.AddDays(dias);

                            lblSocio.Text = "Socio: " + reader["Apellido"] + ", " + reader["Nombre"];
                            lblPlan.Text = "Plan: " + reader["Plan"];
                            lblMonto.Text = "Monto: $" + monto.ToString("N0");
                            lblNuevoVencimiento.Text = "Nuevo vencimiento: " + nuevoVencimiento.ToString("dd/MM/yyyy");
                            lblNuevoVencimiento.ForeColor = Color.LightGreen;

                            btnRegistrar.Enabled = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            if (idSocio == 0)
            {
                MessageBox.Show("Primero buscá un socio.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Registrar el pago de $" + monto.ToString("N0") + "?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection con = Conexion.Obtener())
                {
                    con.Open();
                    using (MySqlTransaction transaccion = con.BeginTransaction())
                    {
                        try
                        {
                            string sqlPago = "INSERT INTO Pagos (IdSocio, Monto, Fecha) " +
                                             "VALUES (@id, @monto, @fecha)";
                            using (MySqlCommand cmd = new MySqlCommand(sqlPago, con, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@id", idSocio);
                                cmd.Parameters.AddWithValue("@monto", monto);
                                cmd.Parameters.AddWithValue("@fecha", DateTime.Today);
                                cmd.ExecuteNonQuery();
                            }

                            string sqlVence = "UPDATE Socios SET FechaVencimiento = @vence " +
                                              "WHERE IdSocio = @id";
                            using (MySqlCommand cmd = new MySqlCommand(sqlVence, con, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@vence", nuevoVencimiento);
                                cmd.Parameters.AddWithValue("@id", idSocio);
                                cmd.ExecuteNonQuery();
                            }

                            transaccion.Commit();
                        }
                        catch
                        {
                            transaccion.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Pago registrado. Nuevo vencimiento: " +
                                nuevoVencimiento.ToString("dd/MM/yyyy"));
                txtDNI.Clear();
                LimpiarDatos();
                txtDNI.Focus();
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
    }
}
