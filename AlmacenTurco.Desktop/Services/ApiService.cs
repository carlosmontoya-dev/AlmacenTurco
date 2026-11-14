using AlmacenTurco.Desktop.DTO;
using AlmacenTurco.Desktop.DTOs;
using AlmacenTurco.Desktop.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace AlmacenTurco.Desktop.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;

        public string? Token { get; private set; }

        public ApiService(string urlBase)
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri(urlBase)
            };
        }

        // INICIAR SESIÓN
        public async Task<LoginResponse?> Login(string usuario, string clave)
        {
            var datos = new
            {
                Usuario = usuario,
                Clave = clave
            };

            var respuesta = await _http.PostAsJsonAsync("api/auth/login", datos);

            if (!respuesta.IsSuccessStatusCode)
            {
                string detalle = await respuesta.Content.ReadAsStringAsync();
                throw new Exception($"Código {(int)respuesta.StatusCode}: {detalle}");
            }

            var resultado = await respuesta.Content.ReadFromJsonAsync<LoginResponse>();

            if (resultado != null)
            {
                Token = resultado.Token;

                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", Token);
            }

            return resultado;
        }

        // OBTENER TODOS LOS ARTÍCULOS
        public async Task<List<ArticuloDTO>> ObtenerArticulos()
        {
            var resultado = await _http.GetFromJsonAsync<List<ArticuloDTO>>("api/articulos");

            return resultado ?? new List<ArticuloDTO>();
        }

        // REGISTRAR ARTÍCULO
        public async Task<bool> CrearArticulo(ArticuloDTO articulo)
        {
            var response = await _http.PostAsJsonAsync("api/articulos", articulo);
            return response.IsSuccessStatusCode;
        }

        // ACTUALIZAR ARTÍCULO
        public async Task<bool> ActualizarArticulo(ArticuloDTO articulo)
        {
            string codigo = Uri.EscapeDataString(articulo.Codigo);

            var response = await _http.PutAsJsonAsync($"api/articulos/{codigo}", articulo);
            return response.IsSuccessStatusCode;
        }

        // ELIMINAR ARTÍCULO
        public async Task<bool> EliminarArticulo(string codigo)
        {
            codigo = Uri.EscapeDataString(codigo);

            var response = await _http.DeleteAsync($"api/articulos/{codigo}");
            return response.IsSuccessStatusCode;
        }

        // --- MÉTODOS PARA CLIENTES ---
        public async Task<List<ClienteDTO>> ObtenerClientes()
        {
            var response = await _http.GetAsync("api/clientes");
            if (!response.IsSuccessStatusCode) return new List<ClienteDTO>();
            return await response.Content.ReadFromJsonAsync<List<ClienteDTO>>() ?? new List<ClienteDTO>();
        }

        public async Task<bool> CrearCliente(ClienteDTO cliente)
        {
            var response = await _http.PostAsJsonAsync("api/clientes", cliente);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ActualizarCliente(ClienteDTO cliente)
        {
            string id = Uri.EscapeDataString(cliente.Identificacion);
            var response = await _http.PutAsJsonAsync($"api/clientes/{id}", cliente);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarCliente(string identificacion)
        {
            string id = Uri.EscapeDataString(identificacion);
            var response = await _http.DeleteAsync($"api/clientes/{id}");
            return response.IsSuccessStatusCode;
        }

        // --- MÉTODOS PARA FACTURAS ---
        public async Task<(bool Exito, string Mensaje)> CrearFactura(CrearFacturaDTO factura)
        {
            var response = await _http.PostAsJsonAsync("api/facturas", factura);

            if (response.IsSuccessStatusCode)
            {
                return (true, "Factura registrada correctamente.");
            }

            string error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? "Error al registrar la factura." : error);
        }
    } // <-- Esta llave faltaba para cerrar la clase ApiService

    // RESPUESTA DEL LOGIN
    public class LoginResponse
    {
        public string Mensaje { get; set; } = "";
        public string Usuario { get; set; } = "";
        public string Rol { get; set; } = "";
        public string Token { get; set; } = "";
    }
}

