
using System;
using System.Windows.Forms;
using AlmacenTurco.Desktop.Services;

namespace AlmacenTurco.Desktop
{
    public partial class FrmArticulos : Form
    {
        private readonly ApiService _api;
        private readonly string _rol;

        // Constructor para el diseñador
        public FrmArticulos()
        {
            InitializeComponent();

            _api = null!;
            _rol = "";
        }

        // Constructor que recibe la sesión
        public FrmArticulos(ApiService api, string rol)
        {
            InitializeComponent();

            _api = api;
            _rol = rol;

            Load += FrmArticulos_Load;
        }

        private async void FrmArticulos_Load(object? sender, EventArgs e)
        {
            try
            {
                dgvArticulos.DataSource = await _api.ObtenerArticulos();

                bool esAdministrador = _rol == "Administrador";

                btnNuevo.Visible = esAdministrador;
                btnGuardar.Visible = esAdministrador;
                btnActualizar.Visible = esAdministrador;
                btnEliminar.Visible = esAdministrador;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los artículos: " + ex.Message);
            }
        }

        private void FrmArticulos_Load_1(object sender, EventArgs e)
        {

        }
    }
}

