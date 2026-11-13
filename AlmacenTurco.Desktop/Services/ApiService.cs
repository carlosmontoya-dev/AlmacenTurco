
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

            var respuesta = await _http.PostAsJsonAsync(
                "api/auth/login", datos);

            if (!respuesta.IsSuccessStatusCode)
                return null;

            var resultado = await respuesta.Content
                .ReadFromJsonAsync<LoginResponse>();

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
            var resultado = await _http.GetFromJsonAsync<List<ArticuloDTO>>(
                "api/articulos");

            return resultado ?? new List<ArticuloDTO>();
        }

        // REGISTRAR ARTÍCULO
        public async Task<bool> CrearArticulo(ArticuloDTO articulo)
        {
            var respuesta = await _http.PostAsJsonAsync(
                "api/articulos", articulo);

            return respuesta.IsSuccessStatusCode;
        }

        // ACTUALIZAR ARTÍCULO
        public async Task<bool> ActualizarArticulo(ArticuloDTO articulo)
        {
            string codigo = Uri.EscapeDataString(articulo.Codigo);

            var respuesta = await _http.PutAsJsonAsync(
                $"api/articulos/{codigo}", articulo);

            return respuesta.IsSuccessStatusCode;
        }

        // ELIMINAR ARTÍCULO
        public async Task<bool> EliminarArticulo(string codigo)
        {
            codigo = Uri.EscapeDataString(codigo);

            var respuesta = await _http.DeleteAsync(
                $"api/articulos/{codigo}");

            return respuesta.IsSuccessStatusCode;
        }
    }

    // RESPUESTA DEL LOGIN
    public class LoginResponse
    {
        public string Mensaje { get; set; } = "";
        public string Usuario { get; set; } = "";
        public string Rol { get; set; } = "";
        public string Token { get; set; } = "";
    }
}

