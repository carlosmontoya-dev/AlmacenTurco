using AlmacenTurco.Desktop.DTO;
using AlmacenTurco.Desktop.DTOs;
using AlmacenTurco.Desktop.Models;
using AlmacenTurco.Desktop.Services;

namespace AlmacenTurco.Desktop.Forms
{
    public partial class FrmFacturacion : Form
    {
        private readonly ApiService _api;
        private List<ClienteDTO> _clientes = new();
        private List<ArticuloDTO> _articulos = new();
        private List<ItemCarrito> _carrito = new();

        // Clase auxiliar solo para mostrar bonito los datos en la tabla antes de enviar
        private class ItemCarrito
        {
            public string Codigo { get; set; } = string.Empty;
            public string Articulo { get; set; } = string.Empty;
            public decimal PrecioUnitario { get; set; }
            public int Cantidad { get; set; }
            public decimal Subtotal => PrecioUnitario * Cantidad;
        }

        public FrmFacturacion(ApiService api)
        {
            InitializeComponent();
            _api = api;
        }

        private async void FrmFacturacion_Load(object sender, EventArgs e)
        {
            await CargarDatosIniciales();
        }

        private async Task CargarDatosIniciales()
        {
            _clientes = await _api.ObtenerClientes();
            cmbClientes.DataSource = null;
            cmbClientes.DataSource = _clientes;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Identificacion";

            _articulos = await _api.ObtenerArticulos();
            cmbArticulos.DataSource = null;
            cmbArticulos.DataSource = _articulos;
            cmbArticulos.DisplayMember = "Nombre";
            cmbArticulos.ValueMember = "Codigo";

            ActualizarInfoArticulo();
        }

        private void cmbArticulos_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarInfoArticulo();
        }

        private void ActualizarInfoArticulo()
        {
            if (cmbArticulos.SelectedItem is ArticuloDTO art)
            {
                lblPrecioStock.Text = $"Precio: {art.Precio:C2}  |  Stock disponible: {art.Stock}";
            }
            else
            {
                lblPrecioStock.Text = "Precio: $0.00  |  Stock: 0";
            }
        }

        private void ActualizarGrillaYTotal()
        {
            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = _carrito.ToList();

            decimal total = _carrito.Sum(i => i.Subtotal);
            lblTotal.Text = $"Total: {total:C2}";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbArticulos.SelectedItem is not ArticuloDTO art)
            {
                MessageBox.Show("Seleccione un artículo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cantidadSolicitada = (int)numCantidad.Value;
            var existente = _carrito.FirstOrDefault(x => x.Codigo == art.Codigo);
            int cantidadTotal = cantidadSolicitada + (existente?.Cantidad ?? 0);

            if (cantidadTotal > art.Stock)
            {
                MessageBox.Show($"Stock insuficiente. Solo hay {art.Stock} unidades disponibles de '{art.Nombre}'.",
                    "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existente != null)
            {
                existente.Cantidad += cantidadSolicitada;
            }
            else
            {
                _carrito.Add(new ItemCarrito
                {
                    Codigo = art.Codigo,
                    Articulo = art.Nombre,
                    PrecioUnitario = art.Precio,
                    Cantidad = cantidadSolicitada
                });
            }

            numCantidad.Value = 1;
            ActualizarGrillaYTotal();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.CurrentRow?.DataBoundItem is ItemCarrito item)
            {
                _carrito.Remove(item);
                ActualizarGrillaYTotal();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            _carrito.Clear();
            numCantidad.Value = 1;
            ActualizarGrillaYTotal();
        }

        private async void btnFacturar_Click(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente para facturar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_carrito.Count == 0)
            {
                MessageBox.Show("Agregue al menos un artículo a la factura.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nuevaFactura = new CrearFacturaDTO
            {
                IdentificacionCliente = cmbClientes.SelectedValue.ToString()!,
                Detalles = _carrito.Select(c => new DetalleFacturaDTO
                {
                    CodigoArticulo = c.Codigo,
                    Cantidad = c.Cantidad
                }).ToList()
            };

            btnFacturar.Enabled = false;
            var resultado = await _api.CrearFactura(nuevaFactura);
            btnFacturar.Enabled = true;

            if (resultado.Exito)
            {
                MessageBox.Show(resultado.Mensaje, "Factura Generada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _carrito.Clear();
                ActualizarGrillaYTotal();
                // Recargamos artículos para reflejar el nuevo stock descontado
                await CargarDatosIniciales();
            }
            else
            {
                MessageBox.Show(resultado.Mensaje, "Error al Facturar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
