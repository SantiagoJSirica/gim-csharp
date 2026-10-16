using MySql.Data.MySqlClient;

namespace GimSirick
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lblContraseña_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;

            if (usuario == "" || contrasena == "")
            {
                MessageBox.Show("Completá usuario y contraseña.");
                return;
            }

            bool loginCorrecto = false;

            try
            {
                using (MySqlConnection con = Conexion.Obtener())
                {
                    con.Open();

                    string sql = "SELECT IdUsuario, Rol FROM Usuarios " +
                                 "WHERE NombreUsuario = @usuario AND Contrasena = @contrasena";

                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@usuario", usuario);
                        cmd.Parameters.AddWithValue("@contrasena", Seguridad.Hashear(contrasena));

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Sesion.IdUsuario = reader.GetInt32("IdUsuario");
                                Sesion.NombreUsuario = usuario;
                                Sesion.Rol = reader.GetString("Rol");
                                loginCorrecto = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return;
            }

            if (!loginCorrecto)
            {
                MessageBox.Show("Usuario o contraseña incorrectos.");
                txtContrasena.Clear();
                txtContrasena.Focus();
                return;
            }

            this.Hide();

            frmMenu menu = new frmMenu();
            menu.ShowDialog();

            if (menu.CerroSesion)
            {
                txtUsuario.Clear();
                txtContrasena.Clear();
                this.Show();
                txtUsuario.Focus();
            }
            else
            {
                this.Close();
            }
        }
    }
    }

