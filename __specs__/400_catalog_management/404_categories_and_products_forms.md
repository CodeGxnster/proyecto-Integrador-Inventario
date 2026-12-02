# 404: Formularios de categorías y productos

## Objetivo

Construir los formularios `FrmCategorias` y `FrmProductos` en `InventarioUce.Presentacion`, integrarlos en el menú de `FrmPrincipal` y mostrar claramente los permisos por rol, mensajes de confirmación/error y alertas visuales de existencia baja.

## Contexto

Los servicios de categorías y productos ya funcionan en `LogicaNegocio`. Falta la interfaz gráfica para que el usuario opere sobre el catálogo.

## Cambios

1. Crear `src/InventarioUce.Presentacion/Formularios/FrmCategorias.cs` (y su `.Designer.cs`):
   - Recibe `IServicioCategorias` e `ISesionActual` por constructor.
   - Muestra una grilla (`DataGridView`) de solo lectura con `Id`, `Name` y `CantidadProductos`.
   - Panel o campos de edición con `Nombre`, botones `Nuevo`, `Guardar`, `Eliminar`, `Limpiar` y `Cerrar`.
   - Al seleccionar una fila, carga los datos en los campos para consultar o modificar.
   - Antes de eliminar, pide confirmación con `MessageBox`.
   - Muestra las confirmaciones y errores devueltos por `ResultadoOperacion` y captura `ExcepcionAutorizacion` por seguridad.
   - Si el usuario actual no es `Administrador`, deshabilita los botones `Nuevo`, `Guardar` y `Eliminar`, deja el campo de nombre en solo lectura e informa que está en modo consulta.

2. Crear `src/InventarioUce.Presentacion/Formularios/FrmProductos.cs` (y su `.Designer.cs`):
   - Recibe `IServicioProductos`, `IServicioCategorias` e `ISesionActual` por constructor.
   - Barra de búsqueda arriba con:
     - Caja de texto para buscar por nombre.
     - Combo de categorías con la opción `"Todas las categorías"` al inicio.
     - Botones `Buscar` y `Limpiar filtros`.
   - Grilla (`DataGridView`) con columnas claras en español: código, nombre, categoría, precio (formato moneda o `N2`), existencia y estado (`Normal` o `Existencia baja`).
   - Resaltar visualmente cada fila cuyo producto tenga `StockBajo == true` (por ejemplo, fondo suave ámbar/rojo claro y texto oscuro legible).
   - Formulario o panel lateral para consultar/editar: nombre, categoría (`ComboBox`), precio (`NumericUpDown` o `TextBox` validado), existencia (`NumericUpDown` entero), y opción rápida de ajuste de existencia o guardado directo.
   - Botones `Nuevo`, `Guardar`, `Ajustar existencia` (opcional si no se hace en el mismo guardado), `Eliminar` y `Cerrar`.
   - Mostrar confirmación antes de eliminar y mostrar advertencias si al guardar el producto queda con existencia baja.
   - Si el usuario actual no es `Administrador`, mantener la pantalla en modo consulta/búsqueda deshabilitando creación, edición, ajuste y borrado.

3. Actualizar `FrmPrincipal` y `Program.cs`:
   - Registrar `FrmCategorias` y `FrmProductos` como transitorios en `Program.cs`.
   - Agregar en `FrmPrincipal` el menú `Catálogo` con las opciones `Categorías` y `Productos` (usando `IServiceProvider` o fábricas inyectadas para abrir cada formulario mediante `ShowDialog()` o ventana controlada, evitando referencias a `AccesoDatos`).

## Verificación

Compilar y probar la aplicación en Windows con `dotnet-win`:

```bash
dotnet-win build src/InventarioUce.sln -c Release
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

Comprobar:

- Con `admin`: crear, editar y eliminar una categoría de prueba; intentar crear una duplicada; intentar eliminar una categoría con productos; crear, buscar por nombre y categoría, editar y verificar el resaltado visual cuando `Stock < 5`.
- Con `vendedor`: abrir ambos formularios y comprobar que puede listar y buscar, pero los controles de modificación están bloqueados.

## Criterios de aceptación

- [ ] `FrmCategorias` y `FrmProductos` existen y funcionan desde `FrmPrincipal`.
- [ ] La búsqueda combinada por nombre y categoría funciona en `FrmProductos`.
- [ ] Los productos con existencia menor al umbral configurado se ven resaltados en la grilla.
- [ ] Todas las operaciones muestran mensajes claros de confirmación, advertencia o error.
- [ ] El rol `Vendedor` solo puede consultar y buscar en la interfaz.
- [ ] `Presentacion` no referencia `AccesoDatos`.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Add category and product management forms`
