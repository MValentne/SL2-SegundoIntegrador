# Diagramas de secuencia — Frontend CheckIn
Flujos de datos de las operaciones disponibles desde el frontend.

## 01 Inicio Resumen

```mermaid
sequenceDiagram
    actor U as Usuario
    participant H as Home.razor
    participant S as IPasajeroService
    participant C as PasajeroApiClient
    participant API as API REST
    U->>H: Abre la página de inicio
    H->>S: ObtenerTodosAsync()
    S->>C: ObtenerTodosAsync()
    C->>API: GET /api/Pasajero
    API-->>C: Lista de pasajeros
    C-->>S: ResultadoApi<List<Pasajero>>
    S-->>H: Resultado
    alt Exito
        H->>H: Calcula total y pasajeros con pasaje
        H-->>U: Muestra las métricas
    else Error
        H-->>U: Muestra mensaje de error
    end
```

## 02 Listar Pasajeros

```mermaid
sequenceDiagram
    actor U as Usuario
    participant P as Pasajeros.razor
    participant S as IPasajeroService
    participant C as PasajeroApiClient
    participant API as API REST
    U->>P: Abre /pasajeros
    P->>S: ObtenerTodosAsync()
    S->>C: ObtenerTodosAsync()
    C->>API: GET /api/Pasajero
    API-->>C: Lista de pasajeros
    C-->>S: ResultadoApi<List<Pasajero>>
    S-->>P: Resultado
    alt Exito
        P->>P: Guarda la lista en memoria
        P-->>U: Muestra tarjetas de pasajeros
    else Error
        P-->>U: Muestra error y opción Reintentar
    end
```

## 03 Buscar En Lista

```mermaid
sequenceDiagram
    actor U as Usuario
    participant P as Pasajeros.razor
    U->>P: Escribe nombre, apellido o documento
    P->>P: Actualiza filtro
    P->>P: Calcula Filtrados sobre la lista en memoria
    P-->>U: Muestra coincidencias (o mensaje sin resultados)
    Note over U,P: No se realiza una petición a la API.
```

## 04 Registrar Pasajero

```mermaid
sequenceDiagram
    actor U as Usuario
    participant N as PasajeroNuevo.razor
    participant F as FormularioPasajero
    participant S as IPasajeroService
    participant C as PasajeroApiClient
    participant API as API REST
    U->>N: Abre /pasajeros/nuevo
    N->>F: Envía DatosPasajero y callback AlGuardar
    U->>F: Completa y envía formulario
    F->>F: Valida campos
    F-->>N: AlGuardar()
    N->>S: CrearAsync(datos)
    S->>C: CrearAsync(datos)
    C->>API: POST /api/Pasajero (JSON)
    API-->>C: Respuesta HTTP
    C-->>S: ResultadoApi
    S-->>N: Resultado
    alt Exito
        N->>N: Navega a /pasajeros
        N-->>U: Muestra la lista
    else Error
        N-->>U: Muestra mensaje de error
    end
```

## 05 Ver Detalle Pasajero Y Equipajes

```mermaid
sequenceDiagram
    actor U as Usuario
    participant P as Pasajeros.razor
    participant D as PasajeroDetalle.razor
    participant S as IPasajeroService
    participant C as PasajeroApiClient
    participant API as API REST
    U->>P: Selecciona Ver detalle
    P-->>U: Navega a /pasajeros/{Id}
    U->>D: Abre detalle
    D->>S: ObtenerPorIdAsync(Id)
    S->>C: ObtenerPorIdAsync(Id)
    C->>API: GET /api/Pasajero/{Id}
    API-->>C: Datos del pasajero y pasaje
    C-->>S: ResultadoApi<Pasajero>
    S-->>D: Resultado
    alt Pasajero encontrado
        D->>S: ObtenerEquipajesAsync(Id)
        S->>C: ObtenerEquipajesAsync(Id)
        C->>API: GET /api/Equipaje/{Id}
        API-->>C: Lista de equipajes
        C-->>S: ResultadoApi<List<Equipaje>>
        S-->>D: Resultado
        D-->>U: Muestra datos, pasaje y equipajes
    else Error
        D-->>U: Muestra error de carga
    end
```

## 06 Editar Pasajero

```mermaid
sequenceDiagram
    actor U as Usuario
    participant D as PasajeroDetalle.razor
    participant F as FormularioPasajero
    participant S as IPasajeroService
    participant C as PasajeroApiClient
    participant API as API REST
    U->>D: Selecciona Editar datos
    D->>D: Crea DatosPasajero desde el pasajero actual
    D->>F: Pasa datos (documento bloqueado) y callback
    U->>F: Modifica datos y guarda
    F->>F: Valida campos
    F-->>D: AlGuardar()
    D->>S: ModificarAsync(Id, datos)
    S->>C: ModificarAsync(Id, datos)
    C->>API: PUT /api/Pasajero/{Id} (JSON)
    API-->>C: Respuesta HTTP
    C-->>S: ResultadoApi
    S-->>D: Resultado
    Note over D,API: La API conserva el pasaje y los equipajes existentes.
    alt Operación exitosa
        D->>D: Cargar() vuelve a consultar pasajero y equipajes
        D-->>U: Muestra datos actualizados
    else Error
        D-->>U: Muestra mensaje de error
    end
```

## 07 Guardar Pasaje

```mermaid
sequenceDiagram
    actor U as Usuario
    participant D as PasajeroDetalle.razor
    participant F as FormularioPasaje
    participant S as IPasajeroService
    participant C as PasajeroApiClient
    participant API as API REST
    U->>F: Completa tipo de vuelo, tarifa y número
    F->>F: Valida campos
    F-->>D: AlGuardar()
    D->>S: GuardarPasajeAsync(Id, datosPasaje)
    S->>C: GuardarPasajeAsync(Id, datosPasaje)
    C->>API: POST /api/Pasaje/{Id} (JSON)
    API-->>C: Respuesta HTTP
    C-->>S: ResultadoApi
    S-->>D: Resultado
    alt Exito
        D->>D: Cargar() consulta nuevamente pasajero y equipajes
        D-->>U: Muestra el pasaje actualizado
    else Error
        D-->>U: Muestra mensaje de error
    end
```

## 08 Consultar Equipajes

```mermaid
sequenceDiagram
    actor U as Usuario
    participant D as PasajeroDetalle.razor
    participant S as IPasajeroService
    participant C as PasajeroApiClient
    participant API as API REST
    Note over D: Al cargar el detalle se ejecuta CargarEquipajes()
    D->>S: ObtenerEquipajesAsync(Id)
    S->>C: ObtenerEquipajesAsync(Id)
    C->>API: GET /api/Equipaje/{Id}
    API-->>C: Lista de equipajes (id, pesoKg)
    C-->>S: ResultadoApi<List<Equipaje>>
    S-->>D: Resultado
    alt Exito
        D->>D: Guarda equipajes en memoria
        D-->>U: Muestra la lista
    else Error
        D-->>U: Muestra error de equipajes
    end
```

## 09 Agregar Equipaje

```mermaid
sequenceDiagram
    actor U as Usuario
    participant D as PasajeroDetalle.razor
    participant S as IPasajeroService
    participant C as PasajeroApiClient
    participant API as API REST
    U->>D: Ingresa peso y confirma Agregar equipaje
    D->>D: Valida DatosEquipaje
    D->>S: AgregarEquipajeAsync(Id, datos)
    S->>C: AgregarEquipajeAsync(Id, datos)
    C->>API: POST /api/Equipaje/{Id} (JSON)
    API-->>C: Respuesta HTTP
    C-->>S: ResultadoApi
    S-->>D: Resultado
    alt Exito
        D->>S: ObtenerEquipajesAsync(Id)
        S->>C: ObtenerEquipajesAsync(Id)
        C->>API: GET /api/Equipaje/{Id}
        API-->>C: Lista actualizada
        C-->>S: ResultadoApi<List<Equipaje>>
        S-->>D: Resultado
        D-->>U: Muestra equipajes actualizados
    else Error
        D-->>U: Muestra mensaje de error
    end
```

## 10 Modificar Equipaje

```mermaid
sequenceDiagram
    actor U as Usuario
    participant D as PasajeroDetalle.razor
    participant S as IPasajeroService
    participant C as PasajeroApiClient
    participant API as API REST
    U->>D: Selecciona Editar peso
    D->>D: Copia equipaje a DatosEquipaje
    U->>D: Modifica peso y guarda
    D->>D: Valida formulario
    D->>S: ActualizarEquipajeAsync(Id, equipajeId, datos)
    S->>C: ActualizarEquipajeAsync(...)
    C->>API: PUT /api/Equipaje/{Id}/{equipajeId} (JSON)
    API-->>C: Respuesta HTTP
    C-->>S: ResultadoApi
    S-->>D: Resultado
    alt Exito
        D->>S: ObtenerEquipajesAsync(Id)
        S->>C: ObtenerEquipajesAsync(Id)
        C->>API: GET /api/Equipaje/{Id}
        API-->>C: Lista actualizada
        C-->>S: ResultadoApi<List<Equipaje>>
        S-->>D: Resultado
        D-->>U: Muestra el peso actualizado
    else Error
        D-->>U: Muestra mensaje de error
    end
```

## 11 Eliminar Equipaje

```mermaid
sequenceDiagram
    actor U as Usuario
    participant D as PasajeroDetalle.razor
    participant S as IPasajeroService
    participant C as PasajeroApiClient
    participant API as API REST
    U->>D: Selecciona Eliminar
    D-->>U: Solicita confirmación
    U->>D: Confirma eliminación
    D->>S: EliminarEquipajeAsync(Id, equipajeId)
    S->>C: EliminarEquipajeAsync(Id, equipajeId)
    C->>API: DELETE /api/Equipaje/{Id}/{equipajeId}
    API-->>C: Respuesta HTTP
    C-->>S: ResultadoApi
    S-->>D: Resultado
    alt Exito
        D->>S: ObtenerEquipajesAsync(Id)
        S->>C: ObtenerEquipajesAsync(Id)
        C->>API: GET /api/Equipaje/{Id}
        API-->>C: Lista actualizada
        C-->>S: ResultadoApi<List<Equipaje>>
        S-->>D: Resultado
        D-->>U: Muestra lista actualizada
    else Error
        D-->>U: Muestra mensaje de error
    end
```

## 12 Eliminar Pasajero Desde Detalle

```mermaid
sequenceDiagram
    actor U as Usuario
    participant D as PasajeroDetalle.razor
    participant S as IPasajeroService
    participant C as PasajeroApiClient
    participant API as API REST
    U->>D: Selecciona Eliminar pasajero
    D-->>U: Solicita confirmación
    U->>D: Confirma eliminación
    D->>S: EliminarAsync(Id)
    S->>C: EliminarAsync(Id)
    C->>API: DELETE /api/Pasajero/{Id}
    API-->>C: Respuesta HTTP
    C-->>S: ResultadoApi
    S-->>D: Resultado
    alt Exito
        D->>D: Navega a /pasajeros
        D-->>U: Muestra la lista
    else Error
        D-->>U: Muestra mensaje de error
    end
```

## 13 Eliminar Pasajero Desde Lista

```mermaid
sequenceDiagram
    actor U as Usuario
    participant T as PasajeroTarjeta
    participant P as Pasajeros.razor
    participant S as IPasajeroService
    participant C as PasajeroApiClient
    participant API as API REST
    U->>T: Selecciona Eliminar
    T-->>U: Solicita confirmación
    U->>T: Confirma eliminación
    T->>P: AlEliminar(Pasajero)
    P->>S: EliminarAsync(pasajero.Id)
    S->>C: EliminarAsync(Id)
    C->>API: DELETE /api/Pasajero/{Id}
    API-->>C: Respuesta HTTP
    C-->>S: ResultadoApi
    S-->>P: Resultado
    alt Exito
        P->>P: Quita pasajero de la lista en memoria
        P-->>U: Actualiza tarjetas y muestra confirmación
    else Error
        P-->>U: Muestra mensaje de error
    end
```
