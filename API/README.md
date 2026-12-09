# CheckInApi

API REST para administrar pasajeros de una aerolínea, como parte del proyecto #1 de teoría de
SL2. Permite consultar, crear, actualizar y eliminar pasajeros, y gestionar su pasaje y sus
equipajes. La persistencia se hace con **Entity Framework Core + SQLite**.

## Requisitos

- .NET SDK 10

## Ejecutar

Desde esta carpeta:

```bash
dotnet run --launch-profile http
```

La API queda disponible en `http://localhost:5129`. En el entorno de desarrollo también se
publica el documento OpenAPI en `http://localhost:5129/openapi/v1.json`.

La base `checkin.db` se crea automáticamente al iniciar (`Database.EnsureCreated()`), no hay
migraciones. Si ya tenías una base creada antes del cambio a clave primaria compuesta en
`Equipajes` (`(PasajeroId, Id)`), borrala y dejala recrear, o aplicá el cambio de esquema a mano;
si no, agregar equipajes a un segundo pasajero falla con `UNIQUE constraint failed: Equipajes.Id`.

## Endpoints de pasajeros

La ruta base es `/api/Pasajero`. Todas las operaciones usan el **ID** del pasajero.

| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/api/Pasajero` | Obtiene todos los pasajeros. |
| `GET` | `/api/Pasajero/{id}` | Busca un pasajero por ID. Devuelve `404` si no existe. |
| `POST` | `/api/Pasajero` | Agrega un pasajero. Devuelve `400` si el documento ya existe o los datos no son válidos. |
| `PUT` | `/api/Pasajero/{id}` | Actualiza el pasajero. Devuelve `400` si el documento no existe o los datos no son válidos. |
| `DELETE` | `/api/Pasajero/{id}` | Elimina el pasajero junto con su pasaje y equipajes. Devuelve `400` si no existe. |

El cuerpo de `POST` y `PUT` es JSON con estos campos:

```json
{
  "nombre": "Ada",
  "apellido": "Lovelace",
  "documento": "12345678",
  "pasajeroFrecuente": "true"
}
```

`Nombre` y `Documento` son obligatorios y el documento es único. Las respuestas de `POST`,
`PUT` y `DELETE` son un mensaje de texto indicando el resultado; los errores de negocio
devuelven `400` con el mensaje correspondiente.

## Endpoints de pasaje

La ruta base es `/api/Pasaje`.

| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/api/Pasaje/{idPasajero}` | Obtiene el pasaje del pasajero. Devuelve `404` si no tiene. |
| `POST` | `/api/Pasaje/{idPasajero}` | Agrega un pasaje. |
| `PUT` | `/api/Pasaje/{idPasajero}` | Actualiza el pasaje y **elimina todos los equipajes** del pasajero, porque cambian las reglas de peso y cantidad. |
| `DELETE` | `/api/Pasaje/{idPasajero}` | Elimina el pasaje y **todos sus equipajes**. |

Cuerpo de `POST` y `PUT`:

```json
{
  "tipoVuelo": "I",
  "tipoTarifa": "P",
  "nroVuelo": "AR1766"
}
```

## Endpoints de equipaje

La ruta base es `/api/Equipaje`. Los IDs de los equipajes son consecutivos: al borrar uno se
renumera el resto y el próximo equipaje ocupa el primer ID libre.

| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/api/Equipaje/{idPasajero}` | Obtiene los equipajes del pasajero, con su `id` y `pesoKg`. Devuelve `404` si el pasajero no existe. |
| `POST` | `/api/Equipaje/{idPasajero}` | Agrega un equipaje con `{ "peso": 10 }`. |
| `PUT` | `/api/Equipaje/{idPasajero}/{idEquipaje}` | Modifica el peso de ese equipaje. Devuelve `400` si supera el máximo permitido. |
| `DELETE` | `/api/Equipaje/{idPasajero}/{idEquipaje}` | Elimina ese equipaje. |

## Reglas de negocio

**Pasaje**

- `TipoVuelo`: `N` (Nacional) o `I` (Internacional).
- `TipoTarifa`: `P` (Primera), `B` (Business), `F` (Economy) o `PE` (Premium Economy).
- `NroVuelo` no puede estar vacío.
- Máximo de equipajes según la tarifa: **P = 1**, **B = 1**, **F = 2**, **PE = 3**.

**Equipaje**

| Tipo de vuelo | 1.º equipaje | Equipajes siguientes |
| --- | --- | --- |
| Nacional (`N`) | 8 kg | 10 kg |
| Internacional (`I`) | 13 kg | 18 kg |

- El peso debe ser mayor a cero y no puede superar el máximo del ítem.
- No se puede agregar equipaje a un pasajero sin pasaje.
- Al modificar o eliminar el pasaje se eliminan los equipajes, porque cambian las reglas
  aplicables.

## Probar la API desde VS Code

El archivo [CheckInApi.http](./CheckInApi.http) contiene ejemplos para probar los endpoints. Para
ejecutarlos desde VS Code, instala la extensión
[REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client), inicia la
API con el comando indicado en **Ejecutar** y selecciona **Send Request** sobre la petición que
quieras probar. No es necesario usar `curl`.

## Persistencia

La implementación activa es `PasajeroRepositoryEF`, registrada en `Program.cs` sobre
`CheckInDbContext`. La cadena de conexión se configura con `ConnectionStrings:CheckInDb`
(por defecto `Data Source=checkin.db`).

Tablas:

| Tabla | Contenido |
| --- | --- |
| `Pasajeros` | Datos del pasajero. `Documento` tiene índice único. |
| `Pasajes` | Relación 1 a 1 con el pasajero (PK/FK `PasajeroId`, borrado en cascada). |
| `Equipajes` | Relación 1 a N con el pasajero (FK `PasajeroId`, borrado en cascada). |

En `Repositories/` también queda `PasajeroRepositoryArchivo`, que guarda los pasajeros en
`pasajeros.txt`. No está activo: para usarlo hay que descomentar las líneas correspondientes en
`Program.cs` y quitar el registro de EF Core.

## Notas de implementación

- `PUT /api/Pasajero/{id}` solo actualiza los datos personales: conserva el pasaje y los
  equipajes que ya tuviera el pasajero.
- `POST /api/Pasajero` devuelve un mensaje, no el ID del pasajero creado. Por eso la web vuelve
  a la lista después del alta.
- La capa de servicios (`PasajeroService`, `CheckInService`, `EquipajeService`) concentra las
  validaciones de negocio y devuelve tuplas `(exito, mensaje)`; los controladores solo traducen
  el resultado a `200`/`400`/`404`.
- `IPasajeroRepository` permite cambiar la persistencia sin tocar servicios ni controladores.
