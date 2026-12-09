# CheckIn — Sistema de check-in de pasajeros

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Blazor Server](https://img.shields.io/badge/Blazor-Server-512BD4?logo=blazor&logoColor=white)](https://learn.microsoft.com/aspnet/core/blazor/)
[![SQLite](https://img.shields.io/badge/SQLite-EF%20Core-003B57?logo=sqlite&logoColor=white)](https://learn.microsoft.com/ef/core/)

[![Architecture diagram of mvalentne/sl2-segundointegrador](https://gitdiagram.com/mvalentne/sl2-segundointegrador/diagram.png)](https://gitdiagram.com/mvalentne/sl2-segundointegrador?utm_source=readme&utm_medium=picture)

Trabajo práctico de **Sistemas de Software II (SL2)**: una API REST para administrar pasajeros de
una aerolínea y una interfaz web que la consume.

Permite registrar pasajeros, asignarles un pasaje (vuelo, tarifa y número de vuelo) y gestionar su
equipaje, aplicando las reglas de cantidad y peso según el tipo de vuelo y la tarifa.

## Arquitectura

```text
┌──────────────────────────┐        HTTP/JSON        ┌──────────────────────────┐
│   Web (Blazor Server)    │ ──────────────────────▶ │   API (ASP.NET Core)     │
│       CheckInWeb         │                         │       CheckInApi         │
│  Páginas .razor          │                         │  Controllers             │
│      ↓                   │                         │      ↓                   │
│  IPasajeroService        │                         │  Servicios de negocio    │
│      ↓                   │                         │      ↓                   │
│  PasajeroApiClient       │                         │  IPasajeroRepository     │
└──────────────────────────┘                         └────────────┬─────────────┘
                                                                  │ EF Core
                                                                  ▼
                                                            SQLite (checkin.db)
```

- **API** (`API/CheckInApi.csproj`): ASP.NET Core Web API en capas
  `Controller → Service → Repository → SQLite`.
- **Web** (`Web/CheckInWeb.csproj`): Blazor Server que consume la API por HTTP. Las páginas
  dependen de la interfaz `IPasajeroService`, no de `HttpClient`, y `Program.cs` decide la
  implementación (API real o datos de ejemplo en memoria).
- **Dominio**: las validaciones de negocio (documento único, reglas de equipaje) viven en los
  modelos y servicios de la API, que es la única fuente de verdad. La web valida lo básico en
  los formularios y muestra los mensajes de error que devuelve la API.

## Stack

| Capa | Tecnología |
| --- | --- |
| Lenguaje / runtime | C# · .NET 10 |
| API | ASP.NET Core Web API + OpenAPI |
| Persistencia | Entity Framework Core + SQLite |
| Interfaz | Blazor Server (componentes `.razor`) |
| HTTP client | `HttpClient` tipado con `IHttpClientFactory` |

## Estructura del repositorio

```text
SL2-SegundoIntegrador/
├── API/
│   ├── Controllers/        Endpoints de Pasajero, Pasaje y Equipaje
│   ├── Servicios/          Lógica de negocio (PasajeroService, CheckInService, EquipajeService)
│   ├── Modelos/            Entidades del dominio + requests + excepciones
│   ├── Repositories/       Contrato IPasajeroRepository + implementaciones EF y archivo
│   ├── CheckInDbContext.cs Mapeo EF Core (Pasajeros, Pasajes, Equipajes)
│   ├── CheckInApi.http     Ejemplos de requests para REST Client
│   └── README.md           Documentación detallada de la API
├── Web/
│   ├── Components/
│   │   ├── Pages/          Pantallas: inicio, lista, alta y detalle
│   │   ├── Shared/         Formularios, tarjeta, alerta, métricas
│   │   └── Layout/         Menú y layout general
│   ├── Services/           IPasajeroService, cliente de la API y datos de ejemplo
│   ├── Models/             Modelos de lectura y de formulario
│   └── README.md           Documentación detallada de la web
├── docs/
│   └── diagramas-secuencia/  Diagramas Mermaid y sus imágenes SVG renderizadas
└── README.md
```

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Dos terminales (la web necesita la API corriendo, salvo en modo datos de ejemplo)

## Puesta en marcha

### 1. Levantar la API

```bash
cd API
dotnet run --launch-profile http
```

- API: <http://localhost:5129>
- OpenAPI (solo en Development): <http://localhost:5129/openapi/v1.json>

La base SQLite `checkin.db` se crea automáticamente al iniciar (`EnsureCreated`).

### 2. Levantar la web

En otra terminal:

```bash
cd Web
dotnet run
```

- Web: <http://localhost:5200>

La web apunta a `http://localhost:5129` por defecto (ver `Web/appsettings.Development.json`).
Si la API no está disponible, la web arranca igual pero muestra *"No se pudo conectar con el
servidor"*.

### Modo sin API

Para trabajar solo con las pantallas, usando datos de ejemplo en memoria:

```json
// Web/appsettings.json
"Api": {
  "BaseUrl": "",
  "UsarDatosDeEjemplo": true
}
```

Los datos se pierden al cerrar la aplicación.

## Endpoints principales

Ruta base: `http://localhost:5129/api`

| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/Pasajero` | Lista todos los pasajeros. |
| `GET` | `/Pasajero/{id}` | Obtiene un pasajero por ID (`404` si no existe). |
| `POST` | `/Pasajero` | Crea un pasajero (`400` si el documento ya existe o los datos son inválidos). |
| `PUT` | `/Pasajero/{id}` | Actualiza un pasajero. |
| `DELETE` | `/Pasajero/{id}` | Elimina un pasajero. |
| `GET` | `/Pasaje/{idPasajero}` | Obtiene el pasaje del pasajero (`404` si no tiene). |
| `POST` | `/Pasaje/{idPasajero}` | Asigna un pasaje. |
| `PUT` | `/Pasaje/{idPasajero}` | Modifica el pasaje **y elimina todos los equipajes** del pasajero. |
| `DELETE` | `/Pasaje/{idPasajero}` | Elimina el pasaje **y sus equipajes**. |
| `GET` | `/Equipaje/{idPasajero}` | Lista los equipajes con su `id` y `pesoKg`. |
| `POST` | `/Equipaje/{idPasajero}` | Agrega un equipaje. |
| `PUT` | `/Equipaje/{idPasajero}/{idEquipaje}` | Modifica el peso de un equipaje. |
| `DELETE` | `/Equipaje/{idPasajero}/{idEquipaje}` | Elimina un equipaje. |

Ejemplos de cuerpos:

```json
// POST /api/Pasajero
{ "nombre": "Ada", "apellido": "Lovelace", "documento": "12345678", "pasajeroFrecuente": "true" }

// POST /api/Pasaje/{id}
{ "tipoVuelo": "I", "tipoTarifa": "P", "nroVuelo": "AR1766" }

// POST /api/Equipaje/{id}
{ "peso": 10 }
```

En `API/CheckInApi.http` hay ejemplos listos para ejecutar con la extensión
[REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) de VS Code.

## Reglas de negocio

**Pasajero**

- `Nombre` y `Documento` son obligatorios.
- El `Documento` es único: no puede haber dos pasajeros con el mismo documento.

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
- Los IDs de equipaje son consecutivos: al eliminar uno, se renumera el resto y el próximo
  equipaje ocupa el primer ID libre.
- Al modificar o eliminar el pasaje se eliminan todos los equipajes, porque cambian las reglas
  aplicables.

## Pantallas de la web

| Ruta | Pantalla |
| --- | --- |
| `/` | Inicio con resumen: pasajeros totales, con pasaje y sin pasaje. |
| `/pasajeros` | Lista con buscador por nombre, apellido o documento. |
| `/pasajeros/nuevo` | Alta de pasajero. |
| `/pasajeros/{id}` | Detalle: editar datos, cargar o cambiar el pasaje y gestionar equipajes. |

## Diagramas de secuencia

Recorrido de cada operación desde la página Razor hasta la API, pasando por `IPasajeroService` y
`PasajeroApiClient`. Las fuentes Mermaid están en
[`docs/diagramas-secuencia/`](docs/diagramas-secuencia/) y las imágenes renderizadas en
[`docs/diagramas-secuencia/img/`](docs/diagramas-secuencia/img/).

<details>
<summary><strong>01 · Inicio y métricas</strong></summary>

![Diagrama de secuencia: inicio y métricas](docs/diagramas-secuencia/img/01_inicio_resumen.svg)

*Fuente: [01_inicio_resumen.mmd](docs/diagramas-secuencia/diagramas/01_inicio_resumen.mmd)*

</details>

<details>
<summary><strong>02 · Listar pasajeros</strong></summary>

![Diagrama de secuencia: listar pasajeros](docs/diagramas-secuencia/img/02_listar_pasajeros.svg)

*Fuente: [02_listar_pasajeros.mmd](docs/diagramas-secuencia/diagramas/02_listar_pasajeros.mmd)*

</details>

<details>
<summary><strong>03 · Buscar en la lista</strong></summary>

![Diagrama de secuencia: buscar en la lista](docs/diagramas-secuencia/img/03_buscar_en_lista.svg)

*Fuente: [03_buscar_en_lista.mmd](docs/diagramas-secuencia/diagramas/03_buscar_en_lista.mmd)*

</details>

<details>
<summary><strong>04 · Registrar pasajero</strong></summary>

![Diagrama de secuencia: registrar pasajero](docs/diagramas-secuencia/img/04_registrar_pasajero.svg)

*Fuente: [04_registrar_pasajero.mmd](docs/diagramas-secuencia/diagramas/04_registrar_pasajero.mmd)*

</details>

<details>
<summary><strong>05 · Ver detalle del pasajero y equipajes</strong></summary>

![Diagrama de secuencia: ver detalle del pasajero y equipajes](docs/diagramas-secuencia/img/05_ver_detalle_pasajero_y_equipajes.svg)

*Fuente: [05_ver_detalle_pasajero_y_equipajes.mmd](docs/diagramas-secuencia/diagramas/05_ver_detalle_pasajero_y_equipajes.mmd)*

</details>

<details>
<summary><strong>06 · Editar pasajero</strong></summary>

![Diagrama de secuencia: editar pasajero](docs/diagramas-secuencia/img/06_editar_pasajero.svg)

*Fuente: [06_editar_pasajero.mmd](docs/diagramas-secuencia/diagramas/06_editar_pasajero.mmd)*

</details>

<details>
<summary><strong>07 · Guardar o actualizar pasaje</strong></summary>

![Diagrama de secuencia: guardar o actualizar pasaje](docs/diagramas-secuencia/img/07_guardar_pasaje.svg)

*Fuente: [07_guardar_pasaje.mmd](docs/diagramas-secuencia/diagramas/07_guardar_pasaje.mmd)*

</details>

<details>
<summary><strong>08 · Consultar equipajes</strong></summary>

![Diagrama de secuencia: consultar equipajes](docs/diagramas-secuencia/img/08_consultar_equipajes.svg)

*Fuente: [08_consultar_equipajes.mmd](docs/diagramas-secuencia/diagramas/08_consultar_equipajes.mmd)*

</details>

<details>
<summary><strong>09 · Agregar equipaje</strong></summary>

![Diagrama de secuencia: agregar equipaje](docs/diagramas-secuencia/img/09_agregar_equipaje.svg)

*Fuente: [09_agregar_equipaje.mmd](docs/diagramas-secuencia/diagramas/09_agregar_equipaje.mmd)*

</details>

<details>
<summary><strong>10 · Modificar equipaje</strong></summary>

![Diagrama de secuencia: modificar equipaje](docs/diagramas-secuencia/img/10_modificar_equipaje.svg)

*Fuente: [10_modificar_equipaje.mmd](docs/diagramas-secuencia/diagramas/10_modificar_equipaje.mmd)*

</details>

<details>
<summary><strong>11 · Eliminar equipaje</strong></summary>

![Diagrama de secuencia: eliminar equipaje](docs/diagramas-secuencia/img/11_eliminar_equipaje.svg)

*Fuente: [11_eliminar_equipaje.mmd](docs/diagramas-secuencia/diagramas/11_eliminar_equipaje.mmd)*

</details>

<details>
<summary><strong>12 · Eliminar pasajero desde el detalle</strong></summary>

![Diagrama de secuencia: eliminar pasajero desde el detalle](docs/diagramas-secuencia/img/12_eliminar_pasajero_desde_detalle.svg)

*Fuente: [12_eliminar_pasajero_desde_detalle.mmd](docs/diagramas-secuencia/diagramas/12_eliminar_pasajero_desde_detalle.mmd)*

</details>

<details>
<summary><strong>13 · Eliminar pasajero desde la lista</strong></summary>

![Diagrama de secuencia: eliminar pasajero desde la lista](docs/diagramas-secuencia/img/13_eliminar_pasajero_desde_lista.svg)

*Fuente: [13_eliminar_pasajero_desde_lista.mmd](docs/diagramas-secuencia/diagramas/13_eliminar_pasajero_desde_lista.mmd)*

</details>

## Configuración

| Proyecto | Clave | Descripción |
| --- | --- | --- |
| API | `ConnectionStrings:CheckInDb` | Cadena de conexión SQLite (`Data Source=checkin.db` por defecto). |
| Web | `Api:BaseUrl` | URL base de la API. También se puede definir con `Api__BaseUrl`. |
| Web | `Api:UsarDatosDeEjemplo` | `true` usa `PasajeroServiceFalso` en memoria y no llama a la API. |

## Limitaciones conocidas

- El documento de un pasajero no se puede cambiar una vez creado (la API lo usa para ubicarlo).
- La búsqueda de la lista se resuelve en memoria; la API no expone filtros.
- `Database.EnsureCreated()` crea el esquema, pero no hay migraciones de EF Core.

## Documentación adicional

- [`API/README.md`](API/README.md) — endpoints, reglas de negocio, persistencia y notas de
  implementación.
- [`Web/README.md`](Web/README.md) — estructura del proyecto Blazor, pantallas y decisiones de
  diseño.
- [`docs/diagramas-secuencia/`](docs/diagramas-secuencia/) — fuentes Mermaid, imágenes SVG y el
  documento con todos los diagramas de secuencia.
