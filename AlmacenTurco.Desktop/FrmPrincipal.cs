
using System;
using System.Windows.Forms;
using AlmacenTurco.Desktop.Services;

namespace AlmacenTurco.Desktop
{
    public partial class FrmPrincipal : Form
    {
        private readonly ApiService _api;
        private readonly string _usuario;
        private readonly string _rol;

        // Constructor para el diseñador
        public FrmPrincipal()
        {
            InitializeComponent();

            _api = null!;
            _usuario = "";
            _rol = "";
        }

        // Constructor que recibe la sesión
        public FrmPrincipal(ApiService api, string usuario, string rol)
        {
            InitializeComponent();

            _api = api;
            _usuario = usuario;
            _rol = rol;

            lblSesion.Text = $"Usuario: {_usuario} | Rol: {_rol}";
            mnuGestion.Visible = _rol == "Administrador";
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
        }

        private void mnuArticulos_Click(object sender, EventArgs e)
        {
            var formulario = new FrmArticulos(_api, _rol);

            formulario.MdiParent = this;
            formulario.Show();
        }
    }
}


