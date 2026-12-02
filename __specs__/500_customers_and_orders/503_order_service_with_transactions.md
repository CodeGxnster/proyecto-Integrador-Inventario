# 503: Servicio de pedidos con transacciones y ajuste de existencias

## Objetivo

Implementar `IServicioPedidos` y `ServicioPedidos` en `InventarioUce.LogicaNegocio` para consultar pedidos por cliente y fecha, crear y editar pedidos recalculando totales y ajustando existencias de forma atómica en una sola transacción, y restringir la eliminación al rol `Administrador`.

## Contexto

El servicio de clientes y el de productos ya existen. Falta el núcleo transaccional del negocio: guardar, modificar y eliminar pedidos sin dejar nunca existencias desfasadas ni registros parciales.

## Cambios

1. Verificar si `IRepositorio<T>` o `IUnidadDeTrabajo` necesitan algún método auxiliar para cargar entidades con seguimiento (por ejemplo, cuando `Consultar()` usa `AsNoTracking()`, asegurarse de poder obtener `Order` con sus `OrderDetails` o consultar `OrderDetail` rastreados dentro de la misma unidad de trabajo). Si se agrega un método pequeño en `IRepositorio<T>` (como `IQueryable<T> ConsultarConSeguimiento()`), mantener intacto el comportamiento existente de `Consultar()`.

2. Crear en `InventarioUce.LogicaNegocio/Servicios` la interfaz `IServicioPedidos` y la clase `ServicioPedidos`:
   - Dependencias por constructor: `IUnidadDeTrabajo`, `IValidator<GuardarPedidoDto>`, `IValidadorPermisos`, `ISesionActual`, `IOptions<OpcionesInventario>`.
   - Métodos:
     - `Task<IReadOnlyList<PedidoResumenDto>> BuscarAsync(FiltroPedidoDto filtro, CancellationToken cancellationToken = default)`:
       - Exige sesión activa.
       - Filtra por `CustomerId` si viene informado y por rango de fechas (`FechaDesde` desde inicio del día y `FechaHasta` hasta fin del día `23:59:59`, si se informan).
       - Ordena del más reciente al más antiguo.
     - `Task<PedidoDetalleDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)`:
       - Exige sesión activa y devuelve cabecera más sus líneas con nombre de producto y subtotal (`Quantity * UnitPrice`).
     - `Task<ResultadoOperacion<PedidoDetalleDto>> CrearAsync(GuardarPedidoDto dto, CancellationToken cancellationToken = default)`:
       - Exige sesión activa (`Administrador` o `Vendedor`).
       - Valida `dto` con `GuardarPedidoValidator`.
       - Verifica que el cliente exista y tenga `IsActive == true`.
       - Toma el `UserId` del usuario en `ISesionActual.Usuario`.
       - Inicia transacción con `IUnidadDeTrabajo.IniciarTransaccionAsync`.
       - Dentro de un bloque `try/catch`:
         - Carga cada producto involucrado; si alguno no existe o su `Stock < linea.Quantity`, revierte la transacción y devuelve fallo claro indicando el producto y su existencia disponible.
         - Descuenta `producto.Stock -= linea.Quantity`, usa `producto.Price` como `UnitPrice`, arma las entidades `OrderDetail`, calcula `Order.Total` como la suma de `Quantity * UnitPrice`.
         - Guarda cabecera y detalles con `GuardarCambiosAsync` y confirma la transacción con `ConfirmarTransaccionAsync`.
         - Si algún producto quedó con `Stock < UmbralExistenciaBajo`, agrega una advertencia clara a `Advertencias` y registra en Serilog.
         - Ante cualquier excepción, ejecuta `RevertirTransaccionAsync`, registra el error y devuelve fallo claro (o relanza si es `ExcepcionAutorizacion`).
     - `Task<ResultadoOperacion<PedidoDetalleDto>> ActualizarAsync(GuardarPedidoDto dto, CancellationToken cancellationToken = default)`:
       - Exige sesión activa (`Administrador` o `Vendedor`).
       - Valida `dto` y verifica que el pedido exista junto con sus líneas anteriores.
       - Verifica que el cliente exista (y que esté activo si se cambió a otro cliente).
       - Inicia transacción:
         - Primero devuelve al `Stock` de cada producto las cantidades de las líneas anteriores del pedido.
         - Luego valida cada línea nueva contra el stock resultante (ya con la devolución aplicada) y descuenta la nueva cantidad. Si no alcanza el stock o falta algún producto, revierte la transacción y devuelve error claro sin guardar nada.
         - Reemplaza las líneas anteriores del pedido por las nuevas, actualiza `CustomerId`, `OrderDate` y recalcula `Total`.
         - Guarda y confirma la transacción; informa advertencias de existencia baja cuando corresponda.
     - `Task<ResultadoOperacion> EliminarAsync(int id, CancellationToken cancellationToken = default)`:
       - Exige rol `Administrador` (`ExigirAdministrador()`).
       - Busca el pedido con sus líneas; si no existe, devuelve fallo.
       - Inicia transacción:
         - Devuelve al `Stock` de cada producto la `Quantity` de cada línea del pedido.
         - Elimina los `OrderDetail` y el `Order`.
         - Guarda y confirma la transacción; ante cualquier fallo, revierte sin cambios parciales.

3. Registrar `IServicioPedidos` con `ServicioPedidos` como `Scoped` en `RegistroDependencias.AgregarInventario`.

## Verificación

```bash
dotnet-win build src/InventarioUce.sln -c Release
```

Revisar que los tres métodos de escritura (`CrearAsync`, `ActualizarAsync`, `EliminarAsync`) manejan `IniciarTransaccionAsync`, `ConfirmarTransaccionAsync` y `RevertirTransaccionAsync`, y que `EliminarAsync` llama a `ExigirAdministrador()` antes de tocar la base de datos.

## Criterios de aceptación

- [ ] `IServicioPedidos` y `ServicioPedidos` están implementados y registrados en DI.
- [ ] `BuscarAsync` filtra por cliente y por rango de fechas.
- [ ] `CrearAsync`, `ActualizarAsync` y `EliminarAsync` ejecutan las modificaciones de pedido y stock en una sola transacción y revierten todo ante fallos.
- [ ] `Order.Total` y `UnitPrice` se calculan en el servicio y nunca dejan stock negativo.
- [ ] `EliminarAsync` exige rol `Administrador` y lanza `ExcepcionAutorizacion` si lo llama un `Vendedor`.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Implement transactional order service with stock updates`
