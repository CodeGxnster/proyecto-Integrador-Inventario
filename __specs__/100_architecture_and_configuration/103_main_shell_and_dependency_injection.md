# 103: Ventana principal e inyección de dependencias

## Objetivo

Reemplazar el formulario de la plantilla por la ventana principal de la aplicación y armar el contenedor de dependencias en el punto de arranque. Al terminar, la ventana debe mostrar el nombre y la versión configurados y el menú básico debe funcionar.

## Contexto

La configuración y el registro ya funcionan. El formulario actual es el `Form1` generado por la plantilla y no usa inyección de dependencias.

## Cambios

1. Eliminar los archivos de `Form1`:
   - `Form1.cs`
   - `Form1.Designer.cs`
   - `Form1.resx`

2. Crear `src/InventarioUce.Presentacion/Formularios/FrmPrincipal.cs` y su archivo de diseñador.

La ventana debe tener:

- Título formado por el nombre y la versión de `OpcionesAplicacion`.
- Tamaño inicial de 1000 por 650 píxeles, tamaño mínimo de 800 por 500 y posición centrada en pantalla.
- Un `MenuStrip` con:
  - `Archivo` y la opción `Salir`.
  - `Ayuda` y la opción `Acerca de`.
- Una `StatusStrip` con el nombre de la aplicación, la versión y el entorno.
- Una etiqueta central con el texto `Sistema de gestión de inventario` y un texto secundario que indique que los módulos se habilitarán en las siguientes etapas.
- El evento de cierre debe pedir confirmación antes de salir.

3. El constructor de `FrmPrincipal` recibe `IOptions<OpcionesAplicacion>` y usa esos valores. No leer la configuración directamente con `ConfigurationManager`.

4. Reescribir `Program.cs` para:

- Cargar la configuración y configurar Serilog como en la sub-especificación anterior.
- Crear un `ServiceCollection`.
- Registrar `IConfiguration` como instancia única.
- Configurar `OpcionesAplicacion` desde la sección `Aplicacion`.
- Registrar `FrmPrincipal` como transitorio.
- Construir el proveedor de servicios.
- Ejecutar `Application.Run` con la instancia resuelta de `FrmPrincipal`.
- Liberar el proveedor al salir.

5. No registrar todavía servicios de acceso a datos ni de lógica de negocio. Eso corresponde a la sub-especificación 104 y a la etapa 200.

6. Agregar al log el inicio y el cierre de la ventana principal.

## Verificación

```bash
dotnet-win build src/InventarioUce.sln -c Release
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

Comprobar:

- La ventana se llama `Inventario UCE 1.0.0` o el valor que tenga la configuración.
- La barra de estado muestra nombre, versión y entorno.
- `Archivo > Salir` pide confirmación y cierra la aplicación.
- `Ayuda > Acerca de` muestra un cuadro con el nombre, la versión y el entorno.
- El log contiene el inicio y el cierre de la ventana.
- No queda ninguna referencia a `Form1`.

## Criterios de aceptación

- [ ] `Form1` fue eliminado.
- [ ] `FrmPrincipal` recibe sus opciones por inyección de dependencias.
- [ ] La ventana muestra los valores de `appsettings.json`.
- [ ] El menú y la barra de estado funcionan.
- [ ] El proveedor de servicios se libera al cerrar.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Add main window shell and dependency injection`
