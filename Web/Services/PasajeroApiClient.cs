using System.Net.Http.Json;
using CheckInWeb.Models;

namespace CheckInWeb.Services;

// Habla con la API real (CheckInApi, clase 2). Traduce las respuestas HTTP a ResultadoApi
// para que las pantallas no sepan nada de HTTP.
//
// La API responde los errores como texto plano ("Ya existe un pasajero con el mismo
// documento.") con código 400 (o 404 al buscar uno que no existe). No hay tipos de error:
// la pantalla solo muestra el mensaje.
public class PasajeroApiClient : IPasajeroService
{
    private const string MensajeSinConexion = "No se pudo conectar con el servidor. Intente nuevamente.";

    private readonly HttpClient http; // Tenemos un cliente http configurado en el front!!!
                                      // Se comunica directamente con la API
    public PasajeroApiClient(HttpClient http)
    {
        this.http = http;
    }

    // !!!!!!!PRESTAR ATENCION EN QUE MANDA Y QUE RETORNA!!!!!!!
    public Task<ResultadoApi<List<Pasajero>>> ObtenerTodosAsync() =>
        Intentar(async () =>
        {
            // GET api/Pasajero
            HttpResponseMessage respuesta = await http.GetAsync("api/Pasajero");
            if (!respuesta.IsSuccessStatusCode)
                //"respuesta" viene de la API, no del frontend
                return ResultadoApi<List<Pasajero>>.Falla(await LeerMensaje(respuesta));

            var lista = await respuesta.Content.ReadFromJsonAsync<List<Pasajero>>() ?? new();
            return ResultadoApi<List<Pasajero>>.Ok(lista);
        });

    public Task<ResultadoApi<Pasajero>> ObtenerPorIdAsync(int id) =>
        Intentar(async () =>
        {
            // GET api/Pasajero/{id}
            HttpResponseMessage respuesta = await http.GetAsync($"api/Pasajero/{id}");
            if (!respuesta.IsSuccessStatusCode)
                return ResultadoApi<Pasajero>.Falla(await LeerMensaje(respuesta));

            var pasajero = await respuesta.Content.ReadFromJsonAsync<Pasajero>();
            return ResultadoApi<Pasajero>.Ok(pasajero!);
        });

    public Task<ResultadoApi> CrearAsync(DatosPasajero datos) =>
        // POST api/Pasajero
        Intentar(async () => await Resultado(await http.PostAsJsonAsync("api/Pasajero", datos)));

    public Task<ResultadoApi> ModificarAsync(int id, DatosPasajero datos) =>
        // PUT api/Pasajero/{id}
        Intentar(async () => await Resultado(await http.PutAsJsonAsync($"api/Pasajero/{id}", datos)));

    public Task<ResultadoApi> EliminarAsync(int id) =>
        // DELETE api/Pasajero/{id}
        Intentar(async () => await Resultado(await http.DeleteAsync($"api/Pasajero/{id}")));

    public Task<ResultadoApi> GuardarPasajeAsync(int pasajeroId, DatosPasaje datos) =>
        // POST api/Pasaje/{pasajeroId}
        Intentar(async () => await Resultado(await http.PostAsJsonAsync($"api/Pasaje/{pasajeroId}", datos)));

    public Task<ResultadoApi<List<Equipaje>>> ObtenerEquipajesAsync(int pasajeroId) =>
        Intentar(async () =>
        {
            // GET api/Equipaje/{pasajeroId}
            HttpResponseMessage respuesta = await http.GetAsync($"api/Equipaje/{pasajeroId}");
            if (!respuesta.IsSuccessStatusCode)
                return ResultadoApi<List<Equipaje>>.Falla(await LeerMensaje(respuesta));

            var lista = await respuesta.Content.ReadFromJsonAsync<List<Equipaje>>() ?? new();
            return ResultadoApi<List<Equipaje>>.Ok(lista);
        });

    public Task<ResultadoApi> AgregarEquipajeAsync(int pasajeroId, DatosEquipaje datos) =>
        // Post api/Equipaje/{pasajeroId}
        Intentar(async () => await Resultado(await http.PostAsJsonAsync($"api/Equipaje/{pasajeroId}", datos)));

    public Task<ResultadoApi> ActualizarEquipajeAsync(int pasajeroId, int equipajeId, DatosEquipaje datos) =>
        // PUT api/Equipaje/{pasajeroId}/{equipajeId}
        Intentar(async () => await Resultado(await http.PutAsJsonAsync($"api/Equipaje/{pasajeroId}/{equipajeId}", datos)));

    public Task<ResultadoApi> EliminarEquipajeAsync(int pasajeroId, int equipajeId) =>
        // DELETE api/Equipaje/{pasajeroId}/{equipajeId}
        Intentar(async () => await Resultado(await http.DeleteAsync($"api/Equipaje/{pasajeroId}/{equipajeId}")));

    // ---- Lo común a todas las operaciones ----

    // Éxito y error vuelven como texto: se lo pasa a la pantalla tal cual
    private static async Task<ResultadoApi> Resultado(HttpResponseMessage respuesta)
    {
        string mensaje = await LeerMensaje(respuesta);
        return respuesta.IsSuccessStatusCode ? ResultadoApi.Ok(mensaje) : ResultadoApi.Falla(mensaje);
    }

    private static async Task<string> LeerMensaje(HttpResponseMessage respuesta)
    {
        string texto = await respuesta.Content.ReadAsStringAsync();
        if (!string.IsNullOrWhiteSpace(texto))
            return texto;

        return respuesta.IsSuccessStatusCode ? "" : $"La API respondió con el código {(int)respuesta.StatusCode}.";
    }

    // Si la API no responde (apagada, puerto equivocado, timeout) no hay código HTTP:
    // se convierte en un resultado con mensaje en lugar de dejar que explote la pantalla.
    private static async Task<ResultadoApi<T>> Intentar<T>(Func<Task<ResultadoApi<T>>> pedido)
    {
        try { return await pedido(); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ResultadoApi<T>.Falla(MensajeSinConexion);
        }
    }

    private static async Task<ResultadoApi> Intentar(Func<Task<ResultadoApi>> pedido)
    {
        try { return await pedido(); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ResultadoApi.Falla(MensajeSinConexion);
        }
    }
}
