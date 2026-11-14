using AlmacenTurco.Desktop.Services;

namespace AlmacenTurco.Desktop.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private async void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            if (string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(clave))
            {
                MessageBox.Show("Ingrese el usuario y la contraseña.");
                return;
            }

            try
            {
                var api = new ApiService("https://api-almacenturco-montoya-afhxg9ewaja8ducc.brazilsouth-01.azurewebsites.net/");

                var resultado = await api.Login(usuario, clave);

                if (resultado == null)
                {
                    MessageBox.Show(
                        "Usuario o contraseña incorrectos.",
                        "Acceso denegado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                var principal = new FrmPrincipal(
                    api,
                    resultado.Usuario,
                    resultado.Rol
                );

                this.Hide();

                principal.FormClosed += (s, args) => this.Close();

                principal.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No fue posible conectar con la API.\n" + ex.Message,
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

    }
}
