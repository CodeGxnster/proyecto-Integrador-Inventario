# 506: Cierre de la etapa y traspaso

## Objetivo

Verificar de extremo a extremo la gestión de clientes y pedidos, confirmar la atomicidad de las transacciones y el ajuste de stock en SQL Server, actualizar `plan.md` y entregar el prompt de traspaso a la etapa 600.

## Contexto

Los servicios y formularios de clientes y pedidos ya están implementados. Falta la verificación integral de esta etapa y su cierre documental.

## Cambios

1. Ejecutar pruebas manuales guiadas de todos los escenarios críticos:
   - Crear un cliente nuevo, crear un pedido con varias líneas y confirmar el descuento de stock.
   - Intentar eliminar ese cliente y confirmar que pasa a `IsActive = 0` conservando sus pedidos.
   - Intentar guardar un pedido con una línea válida y otra con cantidad superior al stock disponible; confirmar que aparece el error y que ninguna línea ni descuento se guardó (sin cambios parciales).
   - Editar el pedido cambiando cantidades o quitando una línea y confirmar que el stock refleja el ajuste exacto.
   - Buscar pedidos por cliente y por rango de fechas.
   - Verificar con `vendedor` que no puede eliminar pedidos, y con `admin` que al eliminar un pedido las existencias vuelven al inventario.

2. Verificar los datos en SQL Server usando `sqlexpress`:

```bash
sqlexpress query -d InventarioUceDb "SELECT Id, Name, Document, IsActive FROM Customers"
sqlexpress query -d InventarioUceDb "SELECT Id, CustomerId, UserId, OrderDate, Total FROM Orders"
sqlexpress query -d InventarioUceDb "SELECT OrderId, ProductId, Quantity, UnitPrice FROM OrderDetails"
sqlexpress query -d InventarioUceDb "SELECT Id, Name, Stock FROM Products"
```

3. Confirmar que `InventarioUce.Presentacion.csproj` sigue sin referenciar `InventarioUce.AccesoDatos` y ejecutar la compilación final:

```bash
dotnet-win build src/InventarioUce.sln -c Release
```

4. Actualizar en `__specs__/plan.md` el estado de la etapa 500 a `terminada`.

5. Revisar `__specs__/deuda_tecnica.md` para asegurar que cualquier hallazgo fuera de alcance quedó anotado, sin borrar entradas existentes.

## Verificación

- `dotnet-win build src/InventarioUce.sln -c Release` compila sin errores.
- Todos los criterios de finalización de `spec.md` están cumplidos.
- `git status` queda limpio tras el commit y la rama `customers-and-orders` tiene un commit por sub-especificación.

## Criterios de aceptación

- [ ] Todos los criterios de finalización de `spec.md` están cumplidos.
- [ ] La etapa 500 figura como `terminada` en `plan.md`.
- [ ] No se hizo merge a `main`.
- [ ] El prompt de traspaso para la etapa 600 está escrito al final de la respuesta.

## Commit

Mensaje sugerido: `Verify customers and orders stage and update plan status`

El commit incluye la actualización del estado en `plan.md`.

## Prompt de traspaso

Al terminar la verificación, escribir en la respuesta final un prompt de traspaso en texto plano para el agente de la etapa 600. Debe incluir:

- Resumen breve del proyecto y estado actual con las etapas 100 a 500 terminadas.
- Etapa a ejecutar: 600, con la ruta `__specs__/600_integration_and_delivery/spec.md`.
- Rama a crear: `integration-and-delivery`, desde `customers-and-orders` si aún no se integró a `main`, o desde `main` si ya está integrada.
- Archivos a leer primero: `plan.md`, `deuda_tecnica.md`, `spec.md` y las sub-especificaciones de la etapa 600 en orden.
- Decisiones de etapas anteriores a respetar: capas, `Presentacion` sin referencia a `AccesoDatos`, `OpcionesInventario`, `ISesionActual`, servicios de catálogo, clientes y pedidos, `dotnet-win` y `sqlexpress`.
- Reglas de trabajo: un commit por sub-especificación, mensajes sin menciones a la metodología, anotar hallazgos fuera de alcance en `deuda_tecnica.md`, no hacer merge a `main`, y por ser la última etapa del plan, terminar con el resumen final del proyecto en lugar de otro traspaso.
