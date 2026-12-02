# 604: Prueba de punta a punta y cierre del proyecto

## Objetivo

Ejecutar la prueba completa de punta a punta con ambos roles sobre la aplicación compilada y publicada, verificar todas las reglas del sistema y de arquitectura, actualizar `plan.md` marcando la etapa 600 como terminada y entregar el resumen final del proyecto.

## Contexto

La integración, el panel de resumen, el `README.md` y la publicación en `publish` ya están listos. Solo falta la validación integral final y el cierre del plan.

## Cambios

1. Ejecutar un recorrido de punta a punta con la aplicación publicada o en modo Release:
   - Como `admin` (`Admin123*`):
     - Verificar los indicadores iniciales en el panel de resumen.
     - Crear una categoría nueva y un producto nuevo en esa categoría con existencia `3` (por debajo del umbral `5`), confirmando la advertencia y el resaltado visual.
     - Registrar un cliente nuevo.
     - Registrar un pedido para ese cliente con el producto creado, verificar el descuento de existencias, el cálculo del total y la actualización de los indicadores del panel (incluidas las ventas del día).
     - Intentar eliminar el cliente con el pedido y confirmar que queda desactivado sin perder el pedido.
     - Intentar eliminar el producto usado en el pedido y confirmar que el sistema lo rechaza.
     - Editar y luego eliminar un pedido de prueba para confirmar que las existencias regresan a su valor anterior.
   - Cerrar sesión e iniciar como `vendedor` (`Vendedor123*`):
     - Confirmar que puede consultar y buscar categorías y productos sin poder crear, editar, ajustar ni eliminar.
     - Confirmar que puede gestionar clientes y registrar pedidos, pero no puede eliminar pedidos.
     - Cerrar sesión y confirmar que vuelve a `FrmLogin`.

2. Verificar estado final de base de datos, dependencias y compilación:

```bash
dotnet-win build src/InventarioUce.sln -c Release
sqlexpress tables -d InventarioUceDb
```

   - Confirmar que `InventarioUce.Presentacion.csproj` no referencia `InventarioUce.AccesoDatos`.
   - Confirmar que en `logs` se registraron las operaciones sin errores fatales ni contraseñas en texto plano.

3. Actualizar en `__specs__/plan.md` el estado de la etapa 600 a `terminada`.

4. Actualizar en `README.md` el estado del proyecto si todavía mencionaba la etapa 600 como pendiente, para que coincida con `plan.md`.

## Verificación

- Todos los criterios de finalización de `spec.md` y de la etapa 600 en `plan.md` se cumplen.
- La compilación Release y la publicación en `publish` funcionan sin errores.
- `git status` queda limpio tras el commit final y la rama `integration-and-delivery` contiene un commit por sub-especificación.

## Criterios de aceptación

- [ ] Todos los criterios de finalización de `spec.md` están cumplidos.
- [ ] El recorrido de punta a punta pasó con `admin` y `vendedor`.
- [ ] La etapa 600 figura como `terminada` en `plan.md` y en `README.md`.
- [ ] No se hizo merge a `main`.
- [ ] La respuesta final incluye un resumen final claro del proyecto terminado.

## Commit

Mensaje sugerido: `Complete end-to-end verification and close project plan`

El commit incluye la actualización final en `plan.md` (y en `README.md` si se ajustó el estado).

## Resumen final

Por ser la última etapa del plan, no se escribe un prompt de traspaso. En la respuesta final, entregar un resumen breve para el usuario con:

- Qué quedó construido en el sistema de gestión de inventario y cómo se organiza en las cinco capas.
- El resultado de las verificaciones de punta a punta con ambos roles y la ubicación de la publicación Release en `publish`.
- El estado final de `plan.md` y `deuda_tecnica.md`.
- Recordatorio de que la rama `integration-and-delivery` está lista para revisión y merge manual hacia `main` cuando el usuario lo decida.
