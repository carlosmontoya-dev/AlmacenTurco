
using AlmacenTurco.Desktop.Models;
using AlmacenTurco.Desktop.Services;
using System;
using System.Windows.Forms;

namespace AlmacenTurco.Desktop.Forms
{
    public partial class FrmArticulos : Form
    {
        private readonly ApiService _api;
        private readonly string _rol;

        // Constructor para el diseñador
        private List<ArticuloDTO> _listaArticulos = new List<ArticuloDTO>();

        public FrmArticulos(ApiService api, string rol)
        {
            InitializeComponent();
            _api = api;
            _rol = rol;
        }

        // Constructor que recibe la sesión

        private async Task CargarArticulos()
        {
            _listaArticulos = await _api.ObtenerArticulos();
            dgvArticulos.DataSource = null;
            dgvArticulos.DataSource = _listaArticulos;
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            txtCodigo.Enabled = true;
            txtCodigo.Focus();
        }

        private void dgvArticulos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvArticulos.Rows[e.RowIndex];

                txtCodigo.Text = fila.Cells["Codigo"].Value?.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value?.ToString();
                txtPrecio.Text = fila.Cells["Precio"].Value?.ToString();
                txtStock.Text = fila.Cells["Stock"].Value?.ToString();

                // Bloqueamos el código para evitar que modifiquen la clave primaria al editar
                txtCodigo.Enabled = false;
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Código y Nombre son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || !int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Ingrese valores numéricos válidos para Precio y Stock.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nuevo = new ArticuloDTO
            {
                Codigo = txtCodigo.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Precio = precio,
                Stock = stock
            };

            bool exito = await _api.CrearArticulo(nuevo);
            if (exito)
            {
                MessageBox.Show("Artículo guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                await CargarArticulos();
            }
            else
            {
                MessageBox.Show("No se pudo guardar el artículo. Verifique que el código no esté repetido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Enabled)
            {
                MessageBox.Show("Seleccione primero un artículo de la tabla para actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || !int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Ingrese valores numéricos válidos para Precio y Stock.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var editado = new ArticuloDTO
            {
                Codigo = txtCodigo.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Precio = precio,
                Stock = stock
            };

            bool exito = await _api.ActualizarArticulo(editado);
            if (exito)
            {
                MessageBox.Show("Artículo actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                await CargarArticulos();
            }
            else
            {
                MessageBox.Show("Error al actualizar el artículo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || txtCodigo.Enabled)
            {
                MessageBox.Show("Seleccione primero un artículo de la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacion = MessageBox.Show($"¿Seguro que desea eliminar el artículo '{txtNombre.Text}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmacion == DialogResult.Yes)
            {
                bool exito = await _api.EliminarArticulo(txtCodigo.Text.Trim());
                if (exito)
                {
                    MessageBox.Show("Artículo eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    await CargarArticulos();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el artículo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(filtro))
            {
                dgvArticulos.DataSource = _listaArticulos;
            }
            else
            {
                var filtrados = _listaArticulos
                    .Where(a => a.Codigo.ToLower().Contains(filtro) || a.Nombre.ToLower().Contains(filtro))
                    .ToList();

                dgvArticulos.DataSource = filtrados;
            }
        }

        private void dgvArticulos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void FrmArticulos_Load_1(object sender, EventArgs e)
        {
            if (_rol != "Administrador")
            {
                btnNuevo.Visible = false;
                btnGuardar.Visible = false;
                btnActualizar.Visible = false;
                btnEliminar.Visible = false;
            }

            await CargarArticulos();
        }
    }
}

