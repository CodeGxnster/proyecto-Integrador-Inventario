# 602: Navegación unificada y panel de resumen en la ventana principal

## Objetivo

Integrar el panel de resumen en el centro de `FrmPrincipal`, organizar la navegación completa hacia todos los módulos respetando el rol del usuario conectado y actualizar los indicadores cada vez que se cierra una pantalla de trabajo.

## Contexto

`IServicioResumen` ya calcula las métricas del sistema, y todos los formularios (`FrmCategorias`, `FrmProductos`, `FrmClientes`, `FrmPedidos`) existen, pero el centro de `FrmPrincipal` aún conserva los textos provisionales de la etapa 100.

## Cambios

1. Actualizar `FrmPrincipal` (código y diseñador):
   - Recibir `IServicioResumen` por constructor junto con las dependencias ya existentes.
   - Reemplazar las etiquetas provisionales del centro por un panel limpio y ordenado con:
     - Encabezado de bienvenida con el nombre del usuario y su rol.
     - Cuatro tarjetas de resumen claras y legibles:
       - `Productos registrados` (valor entero).
       - `Productos con existencia baja` (valor entero, con color de alerta si es mayor a `0`).
       - `Pedidos registrados` (valor entero).
       - `Ventas del día` (valor en formato moneda o `N2`).
     - Botones de acceso directo a los módulos principales (`Categorías`, `Productos`, `Clientes`, `Pedidos`) y un botón `Actualizar resumen`.
   - Mantener el `MenuStrip` completo y coherente:
     - `Archivo`: `Cerrar sesión`, `Salir`.
     - `Catálogo`: `Categorías`, `Productos`.
     - `Operaciones` (o `Ventas`): `Clientes`, `Pedidos`.
     - `Ayuda`: `Estado de la base de datos`, `Acerca de`.
   - Aplicar visibilidad o textos claros según el rol del usuario:
     - Tanto en menú como en accesos rápidos, recordar o reflejar que `Vendedor` entra a `Categorías` y `Productos` en modo consulta (el servicio y los formularios ya bloquean escritura, y los tooltips o subtítulos lo dejan claro).
   - Al abrir cualquier formulario hijo mediante `ShowDialog()`, usar un `IServiceScope` por apertura o resolver el formulario desde el proveedor y, al cerrarse el diálogo, recargar automáticamente los indicadores del panel de resumen.

2. Verificar en `FrmPrincipal` que la carga inicial del panel ocurre en `Load` o `Shown` sin bloquear ni lanzar excepciones no controladas si ocurre un error de consulta (registrando en Serilog y mostrando mensaje claro).

## Verificación

```bash
dotnet-win build src/InventarioUce.sln -c Release
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

Comprobar:

- Al iniciar sesión con `admin` o `vendedor`, el panel muestra las cuatro cifras reales obtenidas de la base de datos.
- Al registrar un producto o crear un pedido y cerrar el formulario hijo, los contadores y las ventas del día en `FrmPrincipal` se actualizan automáticamente.
- Todos los módulos se pueden abrir tanto desde el menú superior como desde los botones de acceso directo.

## Criterios de aceptación

- [ ] `FrmPrincipal` muestra las cuatro tarjetas de resumen con datos reales.
- [ ] El panel se actualiza automáticamente al regresar de cualquier módulo y con el botón `Actualizar resumen`.
- [ ] Todos los módulos son accesibles desde el menú y los accesos directos según el rol.
- [ ] No quedan textos provisionales de la etapa 100 en el centro de `FrmPrincipal`.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Integrate main navigation and live dashboard summary`
