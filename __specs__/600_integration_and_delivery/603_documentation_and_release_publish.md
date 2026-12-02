# 603: Documentación final, deuda técnica y publicación Release

## Objetivo

Completar el `README.md` como guía integral del proyecto, revisar `deuda_tecnica.md` para asegurar que no queden asuntos críticos abiertos y generar la compilación publicada en la carpeta `publish`.

## Contexto

La aplicación ya integra todos los módulos y el panel de resumen. Falta actualizar la documentación para reflejar el sistema completo y preparar la entrega compilada en `publish`.

## Cambios

1. Actualizar `README.md` en la raíz del repositorio (en español, sin emojis ni diagramas) cubriendo todas estas secciones:
   - Descripción general del sistema y sus capacidades actuales.
   - Stack tecnológico real usado (C# .NET 10, Windows Forms `net10.0-windows`, EF Core 10, SQL Server Express, Serilog, FluentValidation, DI).
   - Requisitos previos y herramientas de terminal (`dotnet-win`, `sqlexpress`, sin Visual Studio ni SSMS).
   - Preparación de la base de datos desde cero (`database/crear_base.sql` y `dotnet-win ef database update`).
   - Compilación, ejecución y generación de la publicación en `publish`.
   - Configuración en `appsettings.json`, explicando `ConnectionStrings:InventarioUce`, `Aplicacion`, `Inventario:UmbralExistenciaBajo` y `Serilog`.
   - Usuarios de prueba (`admin` / `Admin123*` y `vendedor` / `Vendedor123*`), qué puede hacer cada rol y la recomendación explícita de cambiar esas contraseñas en un entorno real.
   - Guía breve de uso por módulo (inicio de sesión, panel de resumen, categorías, productos, clientes y pedidos).
   - Estructura del repositorio como lista de rutas y reglas de dependencia entre las cinco capas.
   - Estado del proyecto reflejando las etapas completadas.

2. Revisar `__specs__/deuda_tecnica.md`:
   - Si hay entradas abiertas que afecten la estabilidad, seguridad o criterios de entrega, resolverlas o confirmar con el usuario; si no hay entradas críticas abiertas, dejar constancia en el estado de verificación de la sub-especificación.
   - Nunca borrar ni reescribir entradas existentes sin autorización del dueño del proyecto.

3. Generar la publicación Release en `publish` desde la raíz del repositorio:

```bash
dotnet-win publish src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj -c Release -o publish
```

4. Comprobar que dentro de `publish` se encuentran el ejecutable `InventarioUce.Presentacion.exe`, las bibliotecas compiladas y `appsettings.json`, y que al ejecutar la versión publicada abre y funciona con normalidad. Confirmar con `git status` que `publish/` permanece ignorado por `.gitignore`.

## Verificación

- `README.md` explica instalación, configuración, uso, usuarios de prueba y estructura sin asumir contexto previo.
- `dotnet-win publish` termina sin errores y la aplicación publicada arranca desde `publish/`.
- `deuda_tecnica.md` no tiene entradas críticas abiertas.
- `git status` no muestra archivos dentro de `publish/`.

## Criterios de aceptación

- [ ] `README.md` está completo, claro y actualizado al estado final del sistema.
- [ ] La carpeta `publish` contiene una publicación Release funcional de `InventarioUce.Presentacion`.
- [ ] `publish/` sigue ignorado por Git.
- [ ] No quedan entradas críticas abiertas en `deuda_tecnica.md`.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Complete documentation and verify release publish build`
