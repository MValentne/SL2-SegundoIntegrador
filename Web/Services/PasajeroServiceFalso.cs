using CheckInWeb.Models;

namespace CheckInWeb.Services;

// Datos de ejemplo en memoria. Responde con los mismos mensajes que la API de la clase 2
// (CheckInApi) para poder cambiarlo por el cliente real sin tocar las pantallas.
public class PasajeroServiceFalso : IPasajeroService
{
    private const int DemoraMs = 400; // simula el tiempo de la red para ver "Cargando…"

    private readonly object candado = new();
    private readonly List<Pasajero> pasajeros = new()
    {
        new(1, "Ana", "Gómez", "30111222", "A1", new Pasaje("N", "P", "AR1766")),
        new(2, "Luis", "Paz", "28444555", "B9", null),
        new(3, "Marta", "Ruiz", "33999000", "", new Pasaje("I", "F", "AR1166"))
    };
    private readonly Dictionary<int, List<Equipaje>> equipajesPorPasajero = new()
    {
        [1] = new List<Equipaje> { new Equipaje(1, 7.5) },
        [2] = new List<Equipaje>(),
        [3] = new List<Equipaje> { new Equipaje(1, 12), new Equipaje(2, 15) }
    };
    private int ultimoId = 3;

    public async Task<ResultadoApi<List<Pasajero>>> ObtenerTodosAsync()
    {
        await Task.Delay(DemoraMs);
        lock (candado)
            return ResultadoApi<List<Pasajero>>.Ok(pasajeros.ToList());
    }

    public async Task<ResultadoApi<Pasajero>> ObtenerPorIdAsync(int id)
    {
        await Task.Delay(DemoraMs);
        lock (candado)
        {
            Pasajero? pasajero = pasajeros.FirstOrDefault(p => p.Id == id);
            return pasajero is null
                ? ResultadoApi<Pasajero>.Falla($"No se encontró un pasajero con el ID: {id}")
                : ResultadoApi<Pasajero>.Ok(pasajero);
        }
    }

    public async Task<ResultadoApi> CrearAsync(DatosPasajero datos)
    {
        await Task.Delay(DemoraMs);
        lock (candado)
        {
            if (string.IsNullOrWhiteSpace(datos.Documento))
                return ResultadoApi.Falla("Error al crear el pasajero: El documento no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(datos.Nombre))
                return ResultadoApi.Falla("Error al crear el pasajero: El nombre no puede estar vacío.");
            if (pasajeros.Any(p => p.Documento == datos.Documento))
                return ResultadoApi.Falla("Ya existe un pasajero con el mismo documento.");

            pasajeros.Add(new Pasajero(
                ++ultimoId, datos.Nombre, datos.Apellido, datos.Documento, datos.PasajeroFrecuente, null));
            return ResultadoApi.Ok("Pasajero agregado exitosamente.");
        }
    }

    public async Task<ResultadoApi> ModificarAsync(int id, DatosPasajero datos)
    {
        await Task.Delay(DemoraMs);
        lock (candado)
        {
            int indice = pasajeros.FindIndex(p => p.Id == id);
            if (indice < 0)
                return ResultadoApi.Falla("No existe un pasajero con el ID proporcionado.");

            // "with" copia el registro cambiando solo lo indicado: el pasaje se conserva
            pasajeros[indice] = pasajeros[indice] with
            {
                Nombre = datos.Nombre,
                Apellido = datos.Apellido,
                Documento = datos.Documento,
                PasajeroFrecuente = datos.PasajeroFrecuente
            };
            return ResultadoApi.Ok("Pasajero actualizado exitosamente.");
        }
    }

    public async Task<ResultadoApi> EliminarAsync(int id)
    {
        await Task.Delay(DemoraMs);
        lock (candado)
        {
            return pasajeros.RemoveAll(p => p.Id == id) == 0
                ? ResultadoApi.Falla("No existe un pasajero con el ID proporcionado.")
                : ResultadoApi.Ok("Pasajero eliminado exitosamente.");
        }
    }

    public async Task<ResultadoApi> GuardarPasajeAsync(int pasajeroId, DatosPasaje datos)
    {
        await Task.Delay(DemoraMs);
        lock (candado)
        {
            int indice = pasajeros.FindIndex(p => p.Id == pasajeroId);
            if (indice < 0)
                return ResultadoApi.Falla("Error al agregar el pasaje a un pasajero inexistente.");

            string[] tarifas = { "P", "B", "PE", "F" };
            if ((datos.TipoVuelo != "N" && datos.TipoVuelo != "I")
                || !tarifas.Contains(datos.TipoTarifa)
                || string.IsNullOrWhiteSpace(datos.NroVuelo))
                return ResultadoApi.Falla("Error al agregar el pasaje al pasajero.");

            pasajeros[indice] = pasajeros[indice] with
            {
                Pasaje = new Pasaje(datos.TipoVuelo, datos.TipoTarifa, datos.NroVuelo.Trim().ToUpper())
            };
            return ResultadoApi.Ok("Pasaje agregado correctamente al pasajero.");
        }
    }

    public async Task<ResultadoApi<List<Equipaje>>> ObtenerEquipajesAsync(int pasajeroId)
    {
        await Task.Delay(DemoraMs);
        lock (candado)
        {
            if (pasajeros.All(p => p.Id != pasajeroId))
                return ResultadoApi<List<Equipaje>>.Falla($"No se encontró un pasajero con el ID: {pasajeroId}");

            var lista = equipajesPorPasajero.TryGetValue(pasajeroId, out var equipajes)
                ? equipajes.ToList()
                : new List<Equipaje>();
            return ResultadoApi<List<Equipaje>>.Ok(lista);
        }
    }

    public async Task<ResultadoApi> AgregarEquipajeAsync(int pasajeroId, DatosEquipaje datos)
    {
        await Task.Delay(DemoraMs);
        lock (candado)
        {
            Pasajero? pasajero = pasajeros.FirstOrDefault(p => p.Id == pasajeroId);
            if (pasajero is null)
                return ResultadoApi.Falla("Error al agregar el equipaje a un pasajero inexistente.");
            if (pasajero.Pasaje is null)
                return ResultadoApi.Falla("No se puede agregar equipaje a un pasajero sin pasaje.");

            var equipajes = ObtenerListaEquipajes(pasajeroId);
            int max = MaxEquipajePermitido(pasajero.Pasaje.TipoTarifa);
            if (equipajes.Count >= max)
                return ResultadoApi.Falla($"Se ha alcanzado el límite de equipaje '{max}' para este pasajero.");

            double peso = datos.Peso ?? 0;
            if (peso <= 0)
                return ResultadoApi.Falla("El peso del equipaje debe ser mayor a cero.");

            double pesoMax = PesoMax(pasajero.Pasaje.TipoVuelo, equipajes.Count == 0);
            if (peso > pesoMax)
                return ResultadoApi.Falla($"El Peso del equipaje ingresado de '{peso}'kg supera el máximo establecido de {pesoMax} para este numero de item {equipajes.Count + 1} ");

            int id = equipajes.Count == 0 ? 1 : equipajes.Max(e => e.Id) + 1;
            equipajes.Add(new Equipaje(id, peso));
            return ResultadoApi.Ok("Equipaje agregado correctamente al pasajero.");
        }
    }

    public async Task<ResultadoApi> ActualizarEquipajeAsync(int pasajeroId, int equipajeId, DatosEquipaje datos)
    {
        await Task.Delay(DemoraMs);
        lock (candado)
        {
            Pasajero? pasajero = pasajeros.FirstOrDefault(p => p.Id == pasajeroId);
            if (pasajero is null)
                return ResultadoApi.Falla("Error al actualizar el equipaje de un pasajero inexistente.");
            if (pasajero.Pasaje is null)
                return ResultadoApi.Falla("No se puede actualizar el equipaje de un pasajero sin pasaje.");

            var equipajes = ObtenerListaEquipajes(pasajeroId);
            int indice = equipajes.FindIndex(e => e.Id == equipajeId);
            if (indice < 0)
                return ResultadoApi.Falla("Error al actualizar el equipaje: no se encontró el equipaje especificado.");

            double peso = datos.Peso ?? 0;
            if (peso <= 0)
                return ResultadoApi.Falla("El peso del equipaje debe ser mayor a cero.");

            double pesoMax = PesoMax(pasajero.Pasaje.TipoVuelo, indice == 0);
            if (peso > pesoMax)
                return ResultadoApi.Falla($"El Peso del equipaje ingresado de '{peso}'kg supera el máximo establecido de {pesoMax} para este numero de item {indice + 1} ");

            equipajes[indice] = equipajes[indice] with { PesoKg = peso };
            return ResultadoApi.Ok("Equipaje actualizado correctamente del pasajero.");
        }
    }

    public async Task<ResultadoApi> EliminarEquipajeAsync(int pasajeroId, int equipajeId)
    {
        await Task.Delay(DemoraMs);
        lock (candado)
        {
            Pasajero? pasajero = pasajeros.FirstOrDefault(p => p.Id == pasajeroId);
            if (pasajero is null)
                return ResultadoApi.Falla("Error al eliminar el equipaje de un pasajero inexistente.");

            var equipajes = ObtenerListaEquipajes(pasajeroId);
            int indice = equipajes.FindIndex(e => e.Id == equipajeId);
            if (indice < 0)
                return ResultadoApi.Falla("Error al eliminar el equipaje: no se encontró el equipaje especificado.");

            equipajes.RemoveAt(indice);
            Renumerar(equipajes);
            return ResultadoApi.Ok("Equipaje eliminado correctamente del pasajero.");
        }
    }

    private List<Equipaje> ObtenerListaEquipajes(int pasajeroId)
    {
        if (!equipajesPorPasajero.TryGetValue(pasajeroId, out var equipajes))
        {
            equipajes = new List<Equipaje>();
            equipajesPorPasajero[pasajeroId] = equipajes;
        }
        return equipajes;
    }

    private static void Renumerar(List<Equipaje> equipajes)
    {
        for (int i = 0; i < equipajes.Count; i++)
            equipajes[i] = equipajes[i] with { Id = i + 1 };
    }

    private static int MaxEquipajePermitido(string tipoTarifa) => tipoTarifa.ToUpper() switch
    {
        "P" => 1,
        "B" => 1,
        "F" => 2,
        "PE" => 3,
        _ => 0
    };

    private static double PesoMax(string tipoVuelo, bool esPrimerItem)
    {
        if (esPrimerItem)
            return tipoVuelo.ToUpper() == "I" ? 13.00 : 8.00;
        return tipoVuelo.ToUpper() == "I" ? 18.00 : 10.00;
    }
}
