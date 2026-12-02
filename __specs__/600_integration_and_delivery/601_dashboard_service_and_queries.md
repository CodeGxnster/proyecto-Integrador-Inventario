# 601: Servicio de indicadores para el panel de resumen

## Objetivo

Crear el DTO y el servicio de negocio que calculan los cuatro indicadores del panel principal: cantidad total de productos, cantidad de productos con existencia baja, pedidos registrados y ventas del día.

## Contexto

Los módulos funcionales de catálogo, clientes y pedidos ya existen, pero `FrmPrincipal` todavía no tiene un servicio que resuma el estado actual del negocio.

## Cambios

1. Crear en `InventarioUce.Entidades/Dtos` el DTO `ResumenPanelDto`:
   - `int TotalProductos`
   - `int ProductosStockBajo`
   - `int TotalPedidos`
   - `decimal VentasDelDia`

2. Crear en `InventarioUce.LogicaNegocio/Servicios` la interfaz `IServicioResumen` y la clase `ServicioResumen`:
   - Dependencias por constructor: `IUnidadDeTrabajo`, `IValidadorPermisos` y `IOptions<OpcionesInventario>`.
   - Método `Task<ResumenPanelDto> ObtenerResumenAsync(CancellationToken cancellationToken = default)`:
     - Exige sesión activa (`ExigirSesionActiva()`).
     - Consulta `Product` para contar el total de productos y cuántos tienen `Stock < _opcionesInventario.UmbralExistenciaBajo`.
     - Consulta `Order` para contar el total de pedidos registrados y sumar el `Total` de los pedidos cuya fecha `OrderDate` esté entre `DateTime.Today` (inclusive) y `DateTime.Today.AddDays(1)` (exclusivo). Si no hay pedidos hoy, devuelve `0m`.
     - Devuelve `ResumenPanelDto` sin modificar ninguna entidad.

3. Registrar `IServicioResumen` con `ServicioResumen` como `Scoped` en `RegistroDependencias.AgregarInventario`.

## Verificación

```bash
dotnet-win build src/InventarioUce.sln -c Release
```

Confirmar que `ServicioResumen` usa `IOptions<OpcionesInventario>` para el umbral de existencia baja y no introduce referencias desde `Presentacion` hacia `AccesoDatos`.

## Criterios de aceptación

- [ ] `ResumenPanelDto` existe en `InventarioUce.Entidades.Dtos`.
- [ ] `IServicioResumen` y `ServicioResumen` calculan los cuatro indicadores y exigen sesión activa.
- [ ] `ServicioResumen` está registrado en `RegistroDependencias`.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Add dashboard summary service and metrics DTO`

Antes de confirmar, actualizar en `plan.md` el estado de la etapa 600 a `en progreso`. Ese cambio forma parte de este primer commit.
