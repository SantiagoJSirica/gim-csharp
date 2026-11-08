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
    public partial class frmReportes : Form
    {
        private ScottPlot.WinForms.FormsPlot plotRecaudacion = new ScottPlot.WinForms.FormsPlot();
        private ScottPlot.WinForms.FormsPlot plotPlanes = new ScottPlot.WinForms.FormsPlot();

        public frmReportes()
        {
            InitializeComponent();

            plotRecaudacion.Dock = DockStyle.Fill;
            pnlRecaudacion.Controls.Add(plotRecaudacion);

            plotPlanes.Dock = DockStyle.Fill;
            pnlPlanes.Controls.Add(plotPlanes);

            this.Load += frmReportes_Load;
            btnVolver.Click += btnVolver_Click;
        }

        private void frmReportes_Load(object? sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = Conexion.Obtener())
                {
                    con.Open();
                    CargarIndicadores(con);
                    CargarGraficoRecaudacion(con);
                    CargarGraficoPlanes(con);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private object Consultar(MySqlConnection con, string sql)
        {
            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            {
                return cmd.ExecuteScalar();
            }
        }

        private void CargarIndicadores(MySqlConnection con)
        {
            decimal recaudado = Convert.ToDecimal(Consultar(con,
                "SELECT COALESCE(SUM(Monto), 0) FROM Pagos " +
                "WHERE YEAR(Fecha) = YEAR(CURDATE()) AND MONTH(Fecha) = MONTH(CURDATE())"));

            int alDia = Convert.ToInt32(Consultar(con,
                "SELECT COUNT(*) FROM Socios WHERE FechaVencimiento >= CURDATE()"));

            int vencidos = Convert.ToInt32(Consultar(con,
                "SELECT COUNT(*) FROM Socios " +
                "WHERE FechaVencimiento < CURDATE() OR FechaVencimiento IS NULL"));

            lblRecaudadoMes.Text = "Recaudado este mes: $" + recaudado.ToString("N0");
            lblSociosAlDia.Text = "Socios al día: " + alDia;
            lblSociosVencidos.Text = "Vencidos o sin pago: " + vencidos;
        }

        private void CargarGraficoRecaudacion(MySqlConnection con)
        {
            DateTime primerMes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);

            Dictionary<string, double> totales = new Dictionary<string, double>();
            string sql = "SELECT DATE_FORMAT(Fecha, '%Y-%m') AS Mes, SUM(Monto) AS Total " +
                         "FROM Pagos WHERE Fecha >= @desde " +
                         "GROUP BY DATE_FORMAT(Fecha, '%Y-%m')";

            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@desde", primerMes);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        totales[reader.GetString("Mes")] = Convert.ToDouble(reader["Total"]);
                    }
                }
            }

            double[] valores = new double[6];
            double[] posiciones = new double[6];
            string[] etiquetas = new string[6];

            for (int i = 0; i < 6; i++)
            {
                DateTime mes = primerMes.AddMonths(i);
                string clave = mes.ToString("yyyy-MM");
                valores[i] = totales.ContainsKey(clave) ? totales[clave] : 0;
                posiciones[i] = i;
                etiquetas[i] = mes.ToString("MMM yy");
            }

            ScottPlot.Plot plt = plotRecaudacion.Plot;
            plt.Clear();
            plt.Add.Bars(valores);
            plt.Axes.Bottom.SetTicks(posiciones, etiquetas);
            plt.Axes.Margins(bottom: 0);
            plt.Title("Recaudación por mes ($)");
            EstiloOscuro(plt);
            plotRecaudacion.Refresh();
        }

        private void CargarGraficoPlanes(MySqlConnection con)
        {
            List<double> valores = new List<double>();
            List<string> etiquetas = new List<string>();

            string sql = "SELECT p.Nombre, COUNT(s.IdSocio) AS Cantidad " +
                         "FROM Planes p LEFT JOIN Socios s ON s.IdPlan = p.IdPlan " +
                         "GROUP BY p.IdPlan, p.Nombre ORDER BY p.Nombre";

            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    etiquetas.Add(reader.GetString("Nombre"));
                    valores.Add(Convert.ToDouble(reader["Cantidad"]));
                }
            }

            double[] posiciones = new double[valores.Count];
            for (int i = 0; i < posiciones.Length; i++)
            {
                posiciones[i] = i;
            }

            ScottPlot.Plot plt = plotPlanes.Plot;
            plt.Clear();
            plt.Add.Bars(valores.ToArray());
            plt.Axes.Bottom.SetTicks(posiciones, etiquetas.ToArray());
            plt.Axes.Margins(bottom: 0);
            plt.Title("Socios por plan");
            EstiloOscuro(plt);
            plotPlanes.Refresh();
        }

        private void EstiloOscuro(ScottPlot.Plot plt)
        {
            plt.FigureBackground.Color = ScottPlot.Color.FromHex("#000000");
            plt.DataBackground.Color = ScottPlot.Color.FromHex("#1e1e1e");
            plt.Axes.Color(ScottPlot.Color.FromHex("#d7d7d7"));
            plt.Grid.MajorLineColor = ScottPlot.Color.FromHex("#404040");
        }

        private void btnVolver_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
