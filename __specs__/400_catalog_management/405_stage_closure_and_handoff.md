# 405: Cierre de la etapa y traspaso

## Objetivo

Ejecutar la verificación integral de la gestión de categorías y productos, confirmar el comportamiento con ambos roles y en SQL Server, actualizar `plan.md` y entregar el prompt de traspaso para la etapa 500.

## Contexto

Los DTOs, validadores, servicios y formularios de categorías y productos ya están implementados. Falta la validación final de extremo a extremo de la etapa y el cierre documental.

## Cambios

1. Ejecutar pruebas manuales guiadas con la aplicación en ejecución:
   - Iniciar sesión como `admin` (`Admin123*`):
     - Crear una categoría nueva, modificarla, verificar que no permite nombre duplicado y eliminarla si no tiene productos.
     - Intentar eliminar una categoría con productos y comprobar el mensaje de rechazo.
     - Crear un producto con stock `2`, confirmar que aparece la advertencia de existencia baja y que la fila queda resaltada en `FrmProductos`.
     - Buscar productos solo por texto, solo por categoría y combinando ambos filtros.
     - Confirmar que precio `0` o negativo y stock negativo muestran errores claros de validación.
   - Cerrar sesión e iniciar como `vendedor` (`Vendedor123*`):
     - Confirmar que puede abrir `Categorías` y `Productos`, consultar y buscar, y que no puede crear, modificar, ajustar ni eliminar.

2. Consultar la base de datos con `sqlexpress` para verificar que los registros quedaron persistidos correctamente y limpiar cualquier dato de prueba temporal si se prefiere dejar solo los iniciales:

```bash
sqlexpress query -d InventarioUceDb "SELECT c.Id, c.Name, COUNT(p.Id) AS Productos FROM Categories c LEFT JOIN Products p ON p.CategoryId = c.Id GROUP BY c.Id, c.Name"
sqlexpress query -d InventarioUceDb "SELECT Id, Name, Price, Stock, CategoryId FROM Products"
```

3. Ejecutar la compilación final Release y confirmar que `Presentacion` no referencia `AccesoDatos`:

```bash
dotnet-win build src/InventarioUce.sln -c Release
```

4. Actualizar en `__specs__/plan.md` el estado de la etapa 400 a `terminada`.

5. Revisar `__specs__/deuda_tecnica.md` para confirmar si quedó algún pendiente anotado y no borrar entradas existentes.

## Verificación

- `dotnet-win build src/InventarioUce.sln -c Release` compila sin errores.
- Todos los criterios de finalización de `spec.md` están cumplidos.
- `git status` queda limpio tras el commit y la rama `catalog-management` tiene un commit por sub-especificación.

## Criterios de aceptación

- [ ] Todos los criterios de finalización de `spec.md` están cumplidos.
- [ ] La etapa 400 figura como `terminada` en `plan.md`.
- [ ] No se hizo merge a `main`.
- [ ] El prompt de traspaso para la etapa 500 está escrito al final de la respuesta.

## Commit

Mensaje sugerido: `Verify catalog management stage and update plan status`

El commit incluye la actualización del estado en `plan.md`.

## Prompt de traspaso

Al terminar la verificación, escribir en la respuesta final un prompt de traspaso en texto plano para el agente de la etapa 500. Debe incluir:

- Resumen breve del proyecto y estado actual con las etapas 100 a 400 terminadas.
- Etapa a ejecutar: 500, con la ruta `__specs__/500_customers_and_orders/spec.md`.
- Rama a crear: `customers-and-orders`, desde `catalog-management` si aún no se integró a `main`, o desde `main` si ya está integrada.
- Archivos a leer primero: `plan.md`, `deuda_tecnica.md`, `spec.md` y las sub-especificaciones de la etapa 500 en orden.
- Decisiones de etapas anteriores a respetar: capas, `IUnidadDeTrabajo` con transacciones explícitas, `OpcionesInventario.UmbralExistenciaBajo`, `ResultadoOperacion<T>`, `ISesionActual`, `IValidadorPermisos`, `dotnet-win` y `sqlexpress`.
- Reglas de trabajo: un commit por sub-especificación, mensajes sin menciones a la metodología, anotar hallazgos fuera de alcance en `deuda_tecnica.md`, no hacer merge a `main`, y terminar con el prompt de traspaso a la etapa 600.
