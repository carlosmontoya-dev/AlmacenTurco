using System.Net.Http.Headers;
using System.Net.Http.Json;
using AlmacenTurco.Web.Models;

namespace AlmacenTurco.Web.Services
{
    public class WebApiService
    {
        private readonly HttpClient _http;
        public string? Token { get; private set; }
        public string? UsuarioActual { get; private set; }
        public string? RolActual { get; private set; }
        public bool EstaAutenticado => !string.IsNullOrEmpty(Token);

        public WebApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<bool> LoginAsync(string usuario, string clave)
        {
            var resp = await _http.PostAsJsonAsync("api/auth/login", new LoginRequest { Usuario = usuario, Clave = clave });
            if (!resp.IsSuccessStatusCode) return false;

            var data = await resp.Content.ReadFromJsonAsync<LoginResponse>();
            if (data == null || string.IsNullOrEmpty(data.Token)) return false;

            Token = data.Token;
            UsuarioActual = data.Usuario;
            RolActual = data.Rol;
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);
            return true;
        }

        public void CerrarSesion()
        {
            Token = null;
            UsuarioActual = null;
            RolActual = null;
            _http.DefaultRequestHeaders.Authorization = null;
        }

        // Artículos
        public async Task<List<ArticuloModel>> ObtenerArticulosAsync()
            => await _http.GetFromJsonAsync<List<ArticuloModel>>("api/articulos") ?? new();

        public async Task<bool> CrearArticuloAsync(ArticuloModel art)
            => (await _http.PostAsJsonAsync("api/articulos", art)).IsSuccessStatusCode;

        public async Task<bool> ActualizarArticuloAsync(ArticuloModel art)
            => (await _http.PutAsJsonAsync($"api/articulos/{Uri.EscapeDataString(art.Codigo)}", art)).IsSuccessStatusCode;

        public async Task<bool> EliminarArticuloAsync(string codigo)
            => (await _http.DeleteAsync($"api/articulos/{Uri.EscapeDataString(codigo)}")).IsSuccessStatusCode;

        // Facturas (Maestro - Detalle)
        public async Task<List<FacturaResumenModel>> ObtenerFacturasAsync()
            => await _http.GetFromJsonAsync<List<FacturaResumenModel>>("api/facturas") ?? new();

        public async Task<FacturaDetalleCompletoModel?> ObtenerFacturaDetalleAsync(int idFactura)
            => await _http.GetFromJsonAsync<FacturaDetalleCompletoModel>($"api/facturas/{idFactura}");
    }
}
