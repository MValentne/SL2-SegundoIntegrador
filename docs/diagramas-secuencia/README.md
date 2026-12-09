# Paquete de diagramas de secuencia — Frontend CheckIn

Este paquete contiene diagramas Mermaid del flujo de datos de las operaciones disponibles desde el frontend del proyecto.

## Contenido

1. Inicio y métricas
2. Listar pasajeros
3. Buscar en la lista (filtrado en memoria)
4. Registrar pasajero
5. Ver detalle del pasajero y cargar equipajes
6. Editar pasajero
7. Guardar o actualizar pasaje
8. Consultar equipajes
9. Agregar equipaje
10. Modificar equipaje
11. Eliminar equipaje
12. Eliminar pasajero desde el detalle
13. Eliminar pasajero desde la lista

## Cómo visualizar

- Las versiones renderizadas están en [`img/`](./img/), en formato SVG.
- Abrí los archivos `.mmd` en un editor compatible con Mermaid, por ejemplo VS Code con una extensión de Mermaid.
- También podés copiar el contenido en https://mermaid.live.
- `Diagramas_de_secuencia_frontend.md` reúne todos los diagramas en un solo documento.

## Alcance

Se representa el recorrido desde el usuario y los componentes Razor hasta `IPasajeroService`, `PasajeroApiClient` y la API REST como sistema externo. No se detallan controladores, servicios ni persistencia del backend.

Los diagramas reflejan los archivos del frontend del repositorio (`Web/`). Al editar un pasajero,
la API conserva el pasaje y los equipajes existentes, por lo que el frontend no necesita
reenviarlos.
