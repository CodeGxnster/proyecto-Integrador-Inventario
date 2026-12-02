# 402: Servicio de categorías y reglas de negocio

## Objetivo

Implementar `IServicioCategorias` y `ServicioCategorias` en `InventarioUce.LogicaNegocio` para listar, consultar, crear, modificar y eliminar categorías cumpliendo las validaciones de unicidad, protección ante productos asociados y control de permisos por rol.

## Contexto

Los DTOs y validadores de categorías ya existen, pero todavía no hay un servicio de negocio que consulte o modifique la tabla `Categories`.

## Cambios

1. Crear en `InventarioUce.LogicaNegocio/Servicios` la interfaz `IServicioCategorias` y la clase `ServicioCategorias`:
   - Dependencias por constructor: `IUnidadDeTrabajo`, `IValidator<GuardarCategoriaDto>`, `IValidadorPermisos` y `ILogger<ServicioCategorias>` (o registro equivalente con Serilog).
   - Métodos:
     - `Task<IReadOnlyList<CategoriaDto>> ListarAsync(CancellationToken cancellationToken = default)`: exige sesión activa (`ExigirSesionActiva()`), devuelve las categorías ordenadas por nombre junto con el conteo de productos asociados.
     - `Task<CategoriaDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)`: exige sesión activa y devuelve la categoría o `null` si no existe.
     - `Task<ResultadoOperacion<CategoriaDto>> CrearAsync(GuardarCategoriaDto dto, CancellationToken cancellationToken = default)`:
       - Exige rol `Administrador` (`ExigirAdministrador()`).
       - Valida el DTO con FluentValidation y normaliza espacios del nombre (`Trim()`).
       - Verifica que no exista otra categoría con el mismo nombre (sin distinguir mayúsculas/minúsculas).
       - Inserta la categoría, guarda con `IUnidadDeTrabajo`, registra en el log y devuelve `ResultadoOperacion<CategoriaDto>.Correcto(...)`.
     - `Task<ResultadoOperacion<CategoriaDto>> ActualizarAsync(GuardarCategoriaDto dto, CancellationToken cancellationToken = default)`:
       - Exige rol `Administrador`.
       - Valida el DTO y comprueba que la categoría exista.
       - Verifica que no exista otra categoría distinta (`Id != dto.Id`) con el mismo nombre.
       - Actualiza, guarda, registra en el log y devuelve el resultado.
     - `Task<ResultadoOperacion> EliminarAsync(int id, CancellationToken cancellationToken = default)`:
       - Exige rol `Administrador`.
       - Comprueba que la categoría exista.
       - Verifica si existen productos con `CategoryId == id`. Si tiene al menos uno, devuelve resultado fallido indicando que no se puede eliminar una categoría con productos asociados.
       - Si no tiene productos, elimina la categoría, guarda, registra en el log y devuelve resultado exitoso.

2. Registrar `IServicioCategorias` con `ServicioCategorias` como `Scoped` en `RegistroDependencias.AgregarInventario`.

## Verificación

```bash
dotnet-win build src/InventarioUce.sln -c Release
```

Comprobar que `ServicioCategorias` llama a `ExigirAdministrador()` antes de cualquier operación de escritura y a `ExigirSesionActiva()` en las consultas.

## Criterios de aceptación

- [ ] `IServicioCategorias` y `ServicioCategorias` están implementados y registrados en DI.
- [ ] No se permiten nombres de categoría duplicados.
- [ ] No se permite eliminar una categoría que tenga productos asociados.
- [ ] Crear, actualizar y eliminar exigen rol `Administrador` y lanzan `ExcepcionAutorizacion` si los invoca un `Vendedor`.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Implement category service with validation and role checks`
