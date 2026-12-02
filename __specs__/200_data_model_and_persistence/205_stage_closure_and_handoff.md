# 205: Cierre de la etapa y traspaso

## Objetivo

Verificar que todos los criterios de la etapa 200 se cumplen, actualizar el estado del plan y preparar el traspaso limpio al agente de la etapa 300.

## Contexto

Las entidades, el contexto de EF Core, la migración inicial, los repositorios, la unidad de trabajo y el sembrado de datos ya están implementados y confirmados. Falta la revisión final y el cierre documental de la etapa.

## Cambios

1. Ejecutar la verificación completa desde la raíz del repositorio:

```bash
dotnet-win build src/InventarioUce.sln -c Release
sqlexpress tables -d InventarioUceDb
sqlexpress query -d InventarioUceDb "SELECT COUNT(*) AS Categorias FROM Categories"
sqlexpress query -d InventarioUceDb "SELECT COUNT(*) AS Productos FROM Products"
sqlexpress query -d InventarioUceDb "SELECT COUNT(*) AS Clientes FROM Customers"
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

2. Confirmar que `InventarioUce.Presentacion.csproj` no contiene ninguna referencia directa a `InventarioUce.AccesoDatos`.

3. Revisar que no queden archivos temporales, código de prueba ni cadenas de conexión escritas directamente fuera de `appsettings.json` y de la fábrica de diseño.

4. Actualizar en `__specs__/plan.md` el estado de la etapa 200 a `terminada`.

5. Revisar `__specs__/deuda_tecnica.md`. Si durante la etapa apareció algún pendiente fuera de alcance, confirmar que está anotado. No borrar entradas existentes.

## Verificación

- La compilación Release termina sin errores.
- Las seis tablas del dominio existen y tienen las restricciones configuradas.
- Los datos iniciales se consultan correctamente desde `sqlexpress`.
- La aplicación abre la ventana principal y cierra sin errores.
- `git status` queda limpio después del commit y la rama `data-model-and-persistence` tiene un commit por sub-especificación.

## Criterios de aceptación

- [ ] Todos los criterios de finalización de `spec.md` están cumplidos.
- [ ] La etapa 200 figura como `terminada` en `plan.md`.
- [ ] No se hizo merge a `main`.
- [ ] El prompt de traspaso para la etapa 300 está escrito al final de la respuesta.

## Commit

Mensaje sugerido: `Verify data model stage and update plan status`

El commit incluye la actualización del estado en `plan.md`.

## Prompt de traspaso

Al terminar la verificación, escribir en la respuesta final un prompt de traspaso en texto plano para el agente de la etapa 300. Debe incluir:

- Resumen breve del proyecto y estado actual con las etapas 100 y 200 terminadas.
- Etapa a ejecutar: 300, con la ruta `__specs__/300_authentication_and_authorization/spec.md`.
- Rama a crear: `authentication-and-authorization`, desde `data-model-and-persistence` si aún no se integró a `main`, o desde `main` si ya está integrada.
- Archivos a leer primero: `plan.md`, `deuda_tecnica.md`, `spec.md` y las sub-especificaciones de la etapa 300 en orden.
- Decisiones de las etapas 100 y 200 que debe respetar: capas, ausencia de referencia de `Presentacion` a `AccesoDatos`, entidad `User` existente en `Entidades`, `IUnidadDeTrabajo` e `IInicializadorDatos`, uso obligatorio de `dotnet-win` y `sqlexpress`.
- Reglas de trabajo: un commit por sub-especificación, mensajes sin menciones a la metodología, anotar hallazgos fuera de alcance en `deuda_tecnica.md`, no hacer merge a `main`, y terminar con el prompt de traspaso a la etapa 400.
