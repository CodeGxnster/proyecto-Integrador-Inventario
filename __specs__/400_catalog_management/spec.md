# Etapa 400: Gestión de categorías y productos

## Objetivo

Implementar la gestión completa de categorías y productos con validaciones, búsqueda combinada, control de existencias con alerta de umbral bajo y cumplimiento estricto de los permisos por rol tanto en la capa de negocio como en la interfaz de Windows Forms.

## Alcance

- Agregar `OpcionesInventario` con el umbral de existencia baja (valor inicial 5) en `appsettings.json` y `InventarioUce.Comun`.
- Crear los DTOs de categorías, productos, filtros y ajuste de existencias en `InventarioUce.Entidades`.
- Crear validadores `FluentValidation` para categorías, productos y ajustes de existencia en `InventarioUce.LogicaNegocio`.
- Implementar `IServicioCategorias` y `ServicioCategorias` con validación de unicidad y protección contra eliminación si hay productos asociados.
- Implementar `IServicioProductos` y `ServicioProductos` con búsqueda por nombre y categoría, control de existencias, alerta de umbral bajo y protección contra eliminación si el producto aparece en pedidos.
- Exigir rol `Administrador` en todas las operaciones de escritura del catálogo dentro de los servicios, permitiendo consulta y búsqueda al rol `Vendedor`.
- Crear los formularios `FrmCategorias` y `FrmProductos`, conectarlos desde `FrmPrincipal` y resaltar visualmente los productos con existencia baja.

## Fuera de alcance

- Gestión de clientes y registro o edición de pedidos. Corresponden a la etapa 500.
- Panel de resumen con métricas del día e integración final de navegación. Corresponden a la etapa 600.
- Movimientos históricos de kardex o compras a proveedores.
- Exportación de catálogo a Excel o PDF.
- Pruebas automatizadas.

## Sub-especificaciones

1. `401_catalog_dtos_and_validators.md`: agrega `OpcionesInventario`, los DTOs del catálogo y los validadores con FluentValidation.
2. `402_category_service_and_rules.md`: implementa `IServicioCategorias` y `ServicioCategorias` con reglas de negocio, autorización y registro en DI.
3. `403_product_service_and_stock_control.md`: implementa `IServicioProductos` y `ServicioProductos` con filtros, control de existencias, umbral bajo y autorización.
4. `404_categories_and_products_forms.md`: crea `FrmCategorias` y `FrmProductos`, agrega sus opciones en `FrmPrincipal` y aplica permisos y alertas visuales.
5. `405_stage_closure_and_handoff.md`: prueba todas las operaciones con ambos roles, verifica los datos en SQL Server, actualiza `plan.md` y prepara el traspaso a la etapa 500.

Cada sub-especificación termina con un commit. El mensaje del commit describe el cambio y no menciona la metodología.

## Criterios de finalización

La etapa se considera terminada cuando se cumplen todos estos puntos:

- [ ] Se pueden listar, registrar, consultar, modificar y eliminar categorías.
- [ ] El sistema impide registrar categorías con nombre repetido y no deja eliminar una categoría que tenga productos asociados.
- [ ] Se pueden listar, registrar, consultar, modificar, ajustar existencia y eliminar productos.
- [ ] El sistema impide eliminar un producto que aparezca en algún pedido.
- [ ] El precio mayor a cero y la existencia mayor o igual a cero se validan con FluentValidation antes de guardar.
- [ ] La búsqueda de productos filtra por nombre y se combina con el filtro por categoría.
- [ ] Los productos con existencia menor al umbral configurado se identifican visualmente en la grilla y muestran advertencia al guardar.
- [ ] Todas las operaciones muestran mensajes claros de error o confirmación en español.
- [ ] El rol `Vendedor` puede consultar y buscar, pero no crear, editar, ajustar ni eliminar ni en la interfaz ni en los servicios.
- [ ] `dotnet-win build src/InventarioUce.sln -c Release` compila sin errores.
- [ ] El estado de la etapa 400 en `plan.md` cambia a terminada.

## Decisiones de la etapa

- El umbral de existencia baja vive en `appsettings.json` bajo la sección `Inventario:UmbralExistenciaBajo` con valor inicial `5` y se inyecta con `IOptions<OpcionesInventario>`.
- Un producto se considera con existencia baja cuando su `Stock` es estrictamente menor al umbral configurado (`Stock < UmbralExistenciaBajo`).
- La comparación de unicidad en nombres de categoría ignora espacios al inicio o al final y no distingue entre mayúsculas y minúsculas.
- Cuando `ISesionActual` corresponde a `Vendedor`, las pantallas deshabilitan o mantienen en solo lectura los controles de creación, edición, ajuste y borrado, y los servicios refuerzan la regla lanzando `ExcepcionAutorizacion`.

## Notas para el agente

- Leer `plan.md`, `deuda_tecnica.md` y las especificaciones de la etapa 300 antes de empezar.
- Trabajar en la rama `catalog-management`, creada desde `authentication-and-authorization` si aún no se integró a `main`, o desde `main` si ya está integrada.
- Marcar la etapa 400 como `en progreso` en `plan.md` dentro del primer commit.
- Usar `dotnet-win` para compilar y ejecutar, y `sqlexpress` para comprobar cambios en la base de datos.
- Al terminar, escribir el prompt de traspaso para el agente de la etapa 500.
