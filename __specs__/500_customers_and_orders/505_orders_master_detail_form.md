# 505: Formulario maestro-detalle de pedidos

## Objetivo

Crear el formulario `FrmPedidos` en `InventarioUce.Presentacion` con vista de historial filtrable por cliente y rango de fechas, editor maestro-detalle de líneas de pedido con cálculo automático del total y control de eliminación según el rol.

## Contexto

`IServicioPedidos` y `FrmClientes` ya existen. Falta el formulario maestro-detalle para registrar, editar, consultar y eliminar pedidos desde la interfaz.

## Cambios

1. Crear `src/InventarioUce.Presentacion/Formularios/FrmPedidos.cs` (y su `.Designer.cs`):
   - Recibe `IServicioPedidos`, `IServicioClientes`, `IServicioProductos` e `ISesionActual` por constructor.
   - Sección de consulta/historial:
     - Filtro por cliente (`ComboBox` con `"Todos los clientes"` al inicio), fecha desde y fecha hasta (`DateTimePicker` con casilla de activación o rango por defecto cómodo) y botón `Buscar`.
     - Grilla de pedidos con número de pedido, fecha, cliente, usuario, cantidad de líneas y total.
     - Al seleccionar un pedido, cargar su cabecera y líneas en la vista de detalle para consultarlo o editarlo.
   - Sección maestro-detalle para crear o editar pedido:
     - Combo de cliente (carga solo clientes activos al crear un pedido nuevo; al editar un pedido cuyo cliente fue desactivado luego, asegura que ese cliente aparezca visible mientras se edita).
     - Selector de fecha del pedido.
     - Selector de producto (mostrando nombre, precio y stock disponible) y cantidad (`NumericUpDown` mayor a cero), con botón `Agregar línea` y botón `Quitar línea`.
     - Si el usuario agrega un producto que ya está en la grilla de líneas, sumar la cantidad o avisarle claramente para evitar filas duplicadas.
     - Grilla de líneas del pedido con producto, cantidad, precio unitario y subtotal, recalculando el total general en pantalla cada vez que se agrega, cambia o quita una línea.
   - Botones de acción:
     - `Nuevo pedido`, `Guardar pedido`, `Eliminar pedido` y `Cerrar`.
     - El botón `Eliminar pedido` se deshabilita u oculta cuando `ISesionActual.EsAdministrador` es `false` (rol `Vendedor`), y la pantalla captura `ExcepcionAutorizacion` si ocurriera.
     - Al guardar, si `ResultadoOperacion` trae advertencias de existencia baja, mostrarlas claramente junto con la confirmación del pedido guardado.
     - Al eliminar, pedir confirmación explícita explicando que se devolverán las existencias al inventario.

2. Actualizar `Program.cs` y `FrmPrincipal`:
   - Registrar `FrmPedidos` como transitorio en `Program.cs`.
   - Agregar la opción `Pedidos` dentro del menú `Ventas` (o `Operaciones`) de `FrmPrincipal`.

## Verificación

```bash
dotnet-win build src/InventarioUce.sln -c Release
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

Comprobar:

- Crear un pedido con al menos dos líneas de productos y confirmar que el total se calcula y guarda bien y el stock disminuye en `FrmProductos`.
- Intentar pedir más unidades que el stock disponible y confirmar que no se guarda nada parcial.
- Editar un pedido cambiando cantidades y confirmar que el stock se ajusta correctamente.
- Eliminar un cliente con pedidos desde `FrmClientes` y verificar que pasa a `Inactivo` y no aparece en el combo de nuevos pedidos en `FrmPedidos`.
- Con `vendedor`, confirmar que puede crear pedidos pero no puede eliminarlos; con `admin`, eliminar un pedido y comprobar que devuelve las existencias.

## Criterios de aceptación

- [ ] `FrmPedidos` permite buscar pedidos por cliente y rango de fechas.
- [ ] Permite crear y editar pedidos maestro-detalle con varias líneas y cálculo automático del total.
- [ ] Muestra mensajes claros de validación, stock insuficiente, advertencia de existencia baja y confirmación.
- [ ] Los clientes inactivos no aparecen para pedidos nuevos, pero los pedidos existentes conservan su historial.
- [ ] El rol `Vendedor` no puede eliminar pedidos en `FrmPedidos`.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Add master-detail order management form`
