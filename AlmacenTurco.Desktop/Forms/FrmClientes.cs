using AlmacenTurco.Desktop.DTOs;
using AlmacenTurco.Desktop.Services;

namespace AlmacenTurco.Desktop.Forms 
{
    public partial class FrmClientes : Form
    {
        private readonly ApiService _api;
        private readonly string _rol;
        private List<ClienteDTO> _listaClientes = new List<ClienteDTO>();

        public FrmClientes(ApiService api, string rol)
        {
            InitializeComponent();
            _api = api;
            _rol = rol;
        }

        private async void FrmClientes_Load(object sender, EventArgs e)
        {
            // Solo el Administrador puede eliminar clientes; los demás roles sí pueden crear y editar
            if (_rol != "Administrador")
            {
                btnEliminar.Visible = false;
            }

            await CargarClientes();
        }

        private async Task CargarClientes()
        {
            _listaClientes = await _api.ObtenerClientes();
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = _listaClientes;
        }

        private void LimpiarCampos()
        {
            txtIdentificacion.Clear();
            txtNombre.Clear();
            txtIdentificacion.Enabled = true;
            txtIdentificacion.Focus();
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];

                txtIdentificacion.Text = fila.Cells["Identificacion"].Value?.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value?.ToString();

                // Bloqueamos la identificación para no alterar la llave primaria al editar
                txtIdentificacion.Enabled = false;
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdentificacion.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Identificación y Nombre son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nuevo = new ClienteDTO
            {
                Identificacion = txtIdentificacion.Text.Trim(),
                Nombre = txtNombre.Text.Trim()
            };

            bool exito = await _api.CrearCliente(nuevo);
            if (exito)
            {
                MessageBox.Show("Cliente registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                await CargarClientes();
            }
            else
            {
                MessageBox.Show("No se pudo guardar el cliente. Verifique que la identificación no esté repetida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            if (txtIdentificacion.Enabled)
            {
                MessageBox.Show("Seleccione primero un cliente de la tabla para actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var editado = new ClienteDTO
            {
                Identificacion = txtIdentificacion.Text.Trim(),
                Nombre = txtNombre.Text.Trim()
            };

            bool exito = await _api.ActualizarCliente(editado);
            if (exito)
            {
                MessageBox.Show("Cliente actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                await CargarClientes();
            }
            else
            {
                MessageBox.Show("Error al actualizar el cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdentificacion.Text) || txtIdentificacion.Enabled)
            {
                MessageBox.Show("Seleccione primero un cliente de la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacion = MessageBox.Show($"¿Seguro que desea eliminar al cliente '{txtNombre.Text}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmacion == DialogResult.Yes)
            {
                bool exito = await _api.EliminarCliente(txtIdentificacion.Text.Trim());
                if (exito)
                {
                    MessageBox.Show("Cliente eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    await CargarClientes();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el cliente (puede tener facturas asociadas).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(filtro))
            {
                dgvClientes.DataSource = _listaClientes;
            }
            else
            {
                var filtrados = _listaClientes
                    .Where(c => c.Identificacion.ToLower().Contains(filtro) || c.Nombre.ToLower().Contains(filtro))
                    .ToList();

                dgvClientes.DataSource = filtrados;
            }
        }
    }
}
