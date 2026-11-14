
using System;
using System.Windows.Forms;
using AlmacenTurco.Desktop.Services;
using AlmacenTurco.Desktop.Forms;

namespace AlmacenTurco.Desktop.Forms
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

        private void mnuArticulos_Click(object sender, EventArgs e)
        {
            var formulario = new FrmArticulos(_api, _rol);

            formulario.MdiParent = this;
            formulario.Show();
        }

        private void mnuClientes_Click(object sender, EventArgs e)
        {
            var frmExistente = this.MdiChildren.OfType<FrmClientes>().FirstOrDefault();
            if (frmExistente != null)
            {
                frmExistente.Activate();
                return;
            }

            FrmClientes frm = new FrmClientes(_api, _rol);
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuFacturar_Click_1(object sender, EventArgs e)
        {
            var frmExistente = this.MdiChildren.OfType<FrmFacturacion>().FirstOrDefault();
            if (frmExistente != null)
            {
                frmExistente.Activate();
                return;
            }

            FrmFacturacion frm = new FrmFacturacion(_api);
            frm.MdiParent = this;
            frm.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Application.Exit();
        }
    }
}


