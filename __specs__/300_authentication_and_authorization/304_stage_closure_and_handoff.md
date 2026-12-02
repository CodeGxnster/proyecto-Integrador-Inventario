# 304: Verificación de permisos y cierre de la etapa

## Objetivo

Verificar de forma completa la autenticación, el bloqueo de usuarios inactivos, el cumplimiento de permisos por rol en la capa de negocio y el cierre de la etapa 300 para dar paso a la etapa 400.

## Contexto

El formulario de acceso, el servicio de autenticación, el sembrado de usuarios y el ciclo de cierre de sesión ya están implementados. Falta validar el caso de usuario inactivo, comprobar la guardia de autorización en servicios y actualizar el plan.

## Cambios

1. Probar el caso de usuario inactivo usando `sqlexpress` sobre `vendedor` de forma temporal y luego restaurarlo:

```bash
sqlexpress query -d InventarioUceDb "UPDATE Users SET IsActive = 0 WHERE Username = 'vendedor'"
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

   - Intentar iniciar sesión con `vendedor` / `Vendedor123*`.
   - Confirmar que muestra el mensaje claro indicando que el usuario está inactivo y no entra.
   - Restaurar el estado activo antes de continuar:

```bash
sqlexpress query -d InventarioUceDb "UPDATE Users SET IsActive = 1 WHERE Username = 'vendedor'"
```

2. Verificar mediante revisión del código (o prueba temporal controlada que se retire antes del commit) que `IValidadorPermisos.ExigirAdministrador()` lanza `ExcepcionAutorizacion` si la sesión actual pertenece al rol `Vendedor` o no hay sesión iniciada.

3. Verificar que `InventarioUce.Presentacion.csproj` no referencia `InventarioUce.AccesoDatos` y que no quedaron datos de prueba temporales ni contraseñas en texto plano en la base de datos o en logs.

4. Ejecutar la compilación final Release:

```bash
dotnet-win build src/InventarioUce.sln -c Release
```

5. Actualizar en `__specs__/plan.md` el estado de la etapa 300 a `terminada`.

6. Revisar `__specs__/deuda_tecnica.md` para confirmar que no falte anotar ningún hallazgo pendiente y sin borrar entradas previas.

## Verificación

- `dotnet-win build src/InventarioUce.sln -c Release` compila sin errores.
- `Users` tiene `admin` y `vendedor` activos y con hash PBKDF2.
- Todos los escenarios de login (éxito, clave inválida, usuario inactivo, cierre de sesión) funcionan.
- `git status` queda limpio tras el commit y la rama `authentication-and-authorization` tiene un commit por sub-especificación.

## Criterios de aceptación

- [ ] Todos los criterios de finalización de `spec.md` están cumplidos.
- [ ] El usuario `vendedor` quedó restaurado con `IsActive = 1`.
- [ ] La etapa 300 figura como `terminada` en `plan.md`.
- [ ] No se hizo merge a `main`.
- [ ] El prompt de traspaso para la etapa 400 está escrito al final de la respuesta.

## Commit

Mensaje sugerido: `Verify authentication stage and update plan status`

El commit incluye la actualización del estado en `plan.md`.

## Prompt de traspaso

Al terminar la verificación, escribir en la respuesta final un prompt de traspaso en texto plano para el agente de la etapa 400. Debe incluir:

- Resumen breve del proyecto y estado actual con las etapas 100, 200 y 300 terminadas.
- Etapa a ejecutar: 400, con la ruta `__specs__/400_catalog_management/spec.md`.
- Rama a crear: `catalog-management`, desde `authentication-and-authorization` si aún no se integró a `main`, o desde `main` si ya está integrada.
- Archivos a leer primero: `plan.md`, `deuda_tecnica.md`, `spec.md` y las sub-especificaciones de la etapa 400 en orden.
- Decisiones de las etapas anteriores que debe respetar: capas, `Presentacion` sin referencia a `AccesoDatos`, uso de `ResultadoOperacion<T>`, `ISesionActual`, `IValidadorPermisos`, `IUnidadDeTrabajo`, `dotnet-win` y `sqlexpress`.
- Reglas de trabajo: un commit por sub-especificación, mensajes sin menciones a la metodología, anotar hallazgos fuera de alcance en `deuda_tecnica.md`, no hacer merge a `main`, y terminar con el prompt de traspaso a la etapa 500.
