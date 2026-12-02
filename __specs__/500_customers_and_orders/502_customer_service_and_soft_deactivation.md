# 502: Servicio de clientes y desactivación lógica

## Objetivo

Implementar `IServicioClientes` y `ServicioClientes` para listar, buscar, consultar, crear, editar y eliminar/desactivar clientes, asegurando que un cliente con pedidos conserve su historial y pase a estado inactivo en lugar de borrarse.

## Contexto

Los DTOs y validadores de clientes ya existen. Todavía no hay lógica de negocio para gestionar clientes ni proteger el historial de pedidos.

## Cambios

1. Crear en `InventarioUce.LogicaNegocio/Servicios` la interfaz `IServicioClientes` y la clase `ServicioClientes`:
   - Dependencias por constructor: `IUnidadDeTrabajo`, `IValidator<GuardarClienteDto>`, `IValidadorPermisos`.
   - Métodos:
     - `Task<IReadOnlyList<ClienteDto>> ListarAsync(string? textoBusqueda = null, bool soloActivos = false, CancellationToken cancellationToken = default)`:
       - Exige sesión activa (`ExigirSesionActiva()`).
       - Filtra por `soloActivos` cuando sea `true`.
       - Si `textoBusqueda` tiene contenido, filtra por coincidencia parcial en `Name` o `Document`.
       - Ordena por `Name` e incluye la marca `TienePedidos`.
     - `Task<ClienteDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)`: exige sesión activa y devuelve el cliente o `null`.
     - `Task<ResultadoOperacion<ClienteDto>> CrearAsync(GuardarClienteDto dto, CancellationToken cancellationToken = default)`:
       - Exige sesión activa (permitido a `Administrador` y `Vendedor`).
       - Valida con `GuardarClienteValidator` y normaliza espacios de `Name` y `Document`.
       - Verifica que no exista otro cliente con el mismo `Document`.
       - Crea el cliente con `IsActive = true`, guarda y registra en Serilog.
     - `Task<ResultadoOperacion<ClienteDto>> ActualizarAsync(GuardarClienteDto dto, CancellationToken cancellationToken = default)`:
       - Exige sesión activa.
       - Valida con `GuardarClienteValidator`, verifica que el cliente exista y que ningún otro cliente (`Id != dto.Id`) tenga el mismo `Document`.
       - Actualiza los datos, incluyendo `IsActive` por si se desea reactivar un cliente desactivado, guarda y registra en Serilog.
     - `Task<ResultadoOperacion> EliminarAsync(int id, CancellationToken cancellationToken = default)`:
       - Exige sesión activa.
       - Verifica que el cliente exista.
       - Comprueba si existen pedidos en `Orders` con `CustomerId == id`.
       - Si tiene pedidos: marca `IsActive = false`, guarda cambios, registra en Serilog y devuelve `ResultadoOperacion.Correcto` con un mensaje claro explicando que el cliente tiene historial de pedidos, por lo que fue desactivado en lugar de eliminarse.
       - Si no tiene pedidos: elimina físicamente el registro, guarda cambios y devuelve confirmación de eliminación.

2. Registrar `IServicioClientes` con `ServicioClientes` como `Scoped` en `RegistroDependencias.AgregarInventario`.

## Verificación

```bash
dotnet-win build src/InventarioUce.sln -c Release
```

Confirmar que `ServicioClientes` verifica unicidad de `Document` y distingue correctamente entre borrado físico (sin pedidos) y desactivación (con pedidos).

## Criterios de aceptación

- [ ] `IServicioClientes` y `ServicioClientes` están implementados y registrados en DI.
- [ ] No se permiten dos clientes con el mismo número de documento.
- [ ] `ListarAsync` soporta filtrado por texto y filtro `soloActivos` para los pedidos nuevos.
- [ ] `EliminarAsync` desactiva al cliente si tiene pedidos y lo elimina físicamente solo si no tiene pedidos.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Implement customer service with soft deactivation for history`
