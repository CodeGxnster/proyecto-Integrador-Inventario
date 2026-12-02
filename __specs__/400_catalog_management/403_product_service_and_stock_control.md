# 403: Servicio de productos y control de existencias

## Objetivo

Implementar `IServicioProductos` y `ServicioProductos` para gestionar productos, buscar por nombre y categoría, controlar el stock con alertas cuando quede por debajo del umbral configurado y proteger productos usados en pedidos.

## Contexto

El servicio de categorías ya funciona. Falta el servicio de productos con las reglas de precio, existencia, búsqueda y restricción por pedidos.

## Cambios

1. Crear en `InventarioUce.LogicaNegocio/Servicios` la interfaz `IServicioProductos` y la clase `ServicioProductos`:
   - Dependencias por constructor: `IUnidadDeTrabajo`, `IValidator<GuardarProductoDto>`, `IValidator<AjusteStockDto>`, `IValidadorPermisos`, `IOptions<OpcionesInventario>`.
   - Métodos:
     - `Task<IReadOnlyList<ProductoDto>> BuscarAsync(FiltroProductoDto filtro, CancellationToken cancellationToken = default)`:
       - Exige sesión activa.
       - Filtra por `TextoBusqueda` (si no es vacío, coincidencia parcial por nombre) y por `CategoryId` (si tiene valor mayor a cero), combinando ambos filtros cuando vengan juntos.
       - Proyecta `ProductoDto` incluyendo `CategoryName` y `StockBajo = p.Stock < _opcionesInventario.UmbralExistenciaBajo`.
       - Ordena por nombre de producto.
     - `Task<ProductoDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)`: exige sesión activa y devuelve el producto con su categoría y bandera `StockBajo`.
     - `Task<ResultadoOperacion<ProductoDto>> CrearAsync(GuardarProductoDto dto, CancellationToken cancellationToken = default)`:
       - Exige rol `Administrador`.
       - Valida el DTO con `GuardarProductoValidator`.
       - Verifica que la categoría exista.
       - Crea el producto, guarda cambios y si `Stock < _opcionesInventario.UmbralExistenciaBajo`, incluye una advertencia clara en `ResultadoOperacion<ProductoDto>.Advertencias` y en el log.
     - `Task<ResultadoOperacion<ProductoDto>> ActualizarAsync(GuardarProductoDto dto, CancellationToken cancellationToken = default)`:
       - Exige rol `Administrador`.
       - Valida el DTO, verifica que el producto y la categoría existan, actualiza propiedades y guarda.
       - Emite advertencia si la nueva existencia queda por debajo del umbral configurado.
     - `Task<ResultadoOperacion<ProductoDto>> AjustarStockAsync(AjusteStockDto dto, CancellationToken cancellationToken = default)`:
       - Exige rol `Administrador`.
       - Valida con `AjusteStockValidator`, verifica que el producto exista, actualiza `Stock`, guarda y emite advertencia si queda por debajo del umbral.
     - `Task<ResultadoOperacion> EliminarAsync(int id, CancellationToken cancellationToken = default)`:
       - Exige rol `Administrador`.
       - Comprueba que el producto exista.
       - Verifica en `OrderDetail` si el producto aparece en algún pedido. Si existe al menos un detalle asociado, devuelve resultado fallido explicando que el producto pertenece al historial de pedidos y no puede eliminarse.
       - Si no aparece en pedidos, elimina el producto y guarda cambios.

2. Registrar `IServicioProductos` con `ServicioProductos` como `Scoped` en `RegistroDependencias.AgregarInventario`.

## Verificación

```bash
dotnet-win build src/InventarioUce.sln -c Release
```

Confirmar que:

- `ServicioProductos` usa `IOptions<OpcionesInventario>` para calcular `StockBajo` y las advertencias.
- Toda operación de escritura exige `ExigirAdministrador()`.
- La verificación contra `OrderDetail` evita eliminar productos usados en pedidos.

## Criterios de aceptación

- [ ] `IServicioProductos` y `ServicioProductos` están implementados y registrados en DI.
- [ ] `BuscarAsync` permite filtrar por nombre, por categoría o por ambos criterios a la vez.
- [ ] `CrearAsync`, `ActualizarAsync`, `AjustarStockAsync` y `EliminarAsync` exigen rol `Administrador`.
- [ ] Los productos con existencia menor al umbral configurado se marcan con `StockBajo = true` y generan advertencia.
- [ ] No se permite eliminar un producto presente en `OrderDetails`.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Implement product service, search filters, and stock alerts`
