# Etapa 500: Clientes y pedidos con detalle

## Objetivo

Implementar la gestión de clientes (con desactivación lógica cuando tienen historial) y el módulo maestro-detalle de pedidos con varias líneas, cálculo automático del total, validación de existencias, advertencia de stock bajo y transacciones atómicas para crear, editar y eliminar pedidos.

## Alcance

- Crear DTOs y validadores `FluentValidation` para clientes, pedidos y líneas de detalle.
- Implementar `IServicioClientes` y `ServicioClientes` con búsqueda, unicidad de documento y desactivación automática cuando el cliente ya tiene pedidos.
- Implementar `IServicioPedidos` y `ServicioPedidos` con filtros por cliente y rango de fechas, cálculo de totales, control de existencias, alertas de umbral bajo, transacciones con `IUnidadDeTrabajo` y bloqueo de eliminación de pedidos para `Vendedor`.
- Crear los formularios `FrmClientes` y `FrmPedidos` (maestro-detalle) y conectarlos desde `FrmPrincipal`.
- Garantizar mensajes claros de confirmación, advertencia y error en todas las operaciones.

## Fuera de alcance

- Facturación electrónica, emisión de comprobantes fiscales, pagos o crédito.
- Compras a proveedores.
- Panel de resumen e integración final de navegación. Corresponden a la etapa 600.
- Pruebas automatizadas.

## Sub-especificaciones

1. `501_customers_and_orders_dtos_and_validators.md`: define los DTOs de clientes y pedidos y sus validadores con FluentValidation.
2. `502_customer_service_and_soft_deactivation.md`: implementa `IServicioClientes` y `ServicioClientes` con unicidad de documento y desactivación cuando hay historial.
3. `503_order_service_with_transactions.md`: implementa `IServicioPedidos` y `ServicioPedidos` con transacciones de creación, edición y eliminación, ajuste de stock y permisos por rol.
4. `504_customers_form.md`: crea `FrmClientes` y lo conecta en `FrmPrincipal`.
5. `505_orders_master_detail_form.md`: crea el formulario maestro-detalle `FrmPedidos` y lo conecta en `FrmPrincipal`.
6. `506_stage_closure_and_handoff.md`: verifica flujos transaccionales, desactivación de clientes, permisos y base de datos, actualiza `plan.md` y prepara el traspaso a la etapa 600.

Cada sub-especificación termina con un commit. El mensaje del commit describe el cambio y no menciona la metodología.

## Criterios de finalización

La etapa se considera terminada cuando se cumplen todos estos puntos:

- [ ] Se pueden listar, registrar, consultar, modificar y eliminar clientes.
- [ ] Al intentar eliminar un cliente que ya tiene pedidos, el cliente se desactiva (`IsActive = false`), conserva su historial y deja de mostrarse para pedidos nuevos.
- [ ] Se puede crear un pedido seleccionando un cliente activo, una fecha y una o varias líneas de productos.
- [ ] El total del pedido se calcula automáticamente a partir de las líneas y se guarda en base de datos.
- [ ] No se permite guardar ni editar un pedido si alguna línea supera el stock disponible.
- [ ] El guardado, la edición y la eliminación de pedidos actualizan las existencias dentro de una única transacción; ante cualquier error, se revierte todo sin dejar cambios parciales.
- [ ] Se muestran advertencias cuando un producto queda por debajo del umbral de existencia configurado.
- [ ] Se pueden buscar pedidos por cliente y rango de fechas.
- [ ] El rol `Vendedor` puede gestionar clientes y registrar o consultar pedidos, pero no puede eliminar pedidos ni en la interfaz ni en el servicio.
- [ ] `dotnet-win build src/InventarioUce.sln -c Release` compila sin errores.
- [ ] El estado de la etapa 500 en `plan.md` cambia a terminada.

## Decisiones de la etapa

- El `UnitPrice` de cada línea se toma del precio vigente del `Product` al crear o editar el pedido para evitar inconsistencias desde la interfaz, y el `Total` siempre se recalcula en `ServicioPedidos`.
- Si un cliente enviado al crear un pedido está inactivo (`IsActive == false`), el servicio rechaza la operación. Al editar un pedido existente de un cliente que luego fue desactivado, se permite conservar ese cliente ya asignado o cambiarlo por uno activo.
- Si una misma petición incluye líneas repetidas del mismo producto, se valida la suma total solicitada de ese producto o se rechaza la duplicación de líneas desde la validación para que el usuario consolide la cantidad en una sola fila.
- Tanto `Administrador` como `Vendedor` pueden crear y editar pedidos y gestionar clientes según las reglas de `plan.md`; solo `Administrador` puede eliminar pedidos.

## Notas para el agente

- Leer `plan.md`, `deuda_tecnica.md` y las especificaciones de la etapa 400 antes de empezar.
- Trabajar en la rama `customers-and-orders`, creada desde `catalog-management` si aún no se integró a `main`, o desde `main` si ya está integrada.
- Marcar la etapa 500 como `en progreso` en `plan.md` dentro del primer commit.
- Verificar que `Presentacion` siga sin referenciar `AccesoDatos`.
- Al terminar, escribir el prompt de traspaso para el agente de la etapa 600.
