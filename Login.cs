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

                                MessageBox.Show("Bienvenido " + usuario + " (" + Sesion.Rol + ")");
                            }
                            else
                            {
                                MessageBox.Show("Usuario o contraseña incorrectos.");
                                txtContrasena.Clear();
                                txtContrasena.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
        }
    }
}
