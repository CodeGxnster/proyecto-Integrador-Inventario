# 102: Configuración centralizada y registro de eventos

## Objetivo

Agregar la configuración de la aplicación en `appsettings.json`, las clases de opciones y el registro con Serilog. Al terminar, la aplicación debe leer su nombre y versión desde el archivo, escribir en consola y en un archivo diario, y capturar los errores no controlados.

## Contexto

La solución ya compila con los cinco proyectos. Todavía se ejecuta el `Form1` generado por la plantilla y no existe configuración ni registro.

## Paquetes

Agregar a `InventarioUce.Presentacion` los paquetes necesarios. Usar la versión estable más reciente compatible con `net10.0`.

- `Microsoft.Extensions.Configuration`
- `Microsoft.Extensions.Configuration.Json`
- `Microsoft.Extensions.Configuration.Binder`
- `Microsoft.Extensions.DependencyInjection`
- `Microsoft.Extensions.Options.ConfigurationExtensions`
- `Serilog`
- `Serilog.Extensions.Logging`
- `Serilog.Settings.Configuration`
- `Serilog.Sinks.Console`
- `Serilog.Sinks.File`

No agregar paquetes a los otros proyectos en esta sub-especificación.

## Cambios

1. Crear `src/InventarioUce.Presentacion/appsettings.json` con esta estructura:

```json
{
  "ConnectionStrings": {
    "InventarioUce": "Server=localhost\\SQLEXPRESS;Database=InventarioUceDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;Connect Timeout=5"
  },
  "Aplicacion": {
    "Nombre": "Inventario UCE",
    "Version": "1.0.0",
    "Entorno": "Desarrollo"
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "Console"
      },
      {
        "Name": "File",
        "Args": {
          "path": "logs/inventario-.log",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 14
        }
      }
    ],
    "Enrich": [
      "FromLogContext"
    ]
  }
}
```

2. Configurar el archivo para que se copie a la carpeta de salida. En `InventarioUce.Presentacion.csproj`:

```xml
<ItemGroup>
  <None Update="appsettings.json" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

3. Crear en `InventarioUce.Comun` la carpeta `Configuracion` y la clase `OpcionesAplicacion`:

- Espacio de nombres `InventarioUce.Comun.Configuracion`.
- Constante `Seccion` con el valor `Aplicacion`.
- Propiedades `Nombre`, `Version` y `Entorno`, todas de tipo `string`, con valor inicial vacío.

4. Reescribir `Program.cs` de la presentación para:

- Construir la configuración desde `AppContext.BaseDirectory` con `appsettings.json` obligatorio.
- Configurar Serilog con `ReadFrom.Configuration`.
- Registrar el inicio de la aplicación con el nombre y la versión.
- Capturar errores no controlados de la interfaz con `Application.ThreadException` y errores no controlados del proceso con `AppDomain.CurrentDomain.UnhandledException`. Registrar el error y mostrar un mensaje al usuario.
- Cerrar y vaciar el registro con `Log.CloseAndFlush()` en un bloque `finally`.
- Si el archivo de configuración no existe o no se puede leer, mostrar un mensaje claro y terminar sin una excepción sin controlar.

5. Mantener `ApplicationConfiguration.Initialize()` antes de crear formularios.

6. Dejar listas la clase de opciones y la configuración. El contenedor de dependencias se arma en la sub-especificación 103, que registrará `IConfiguration` y `OpcionesAplicacion`.

## Verificación

```bash
dotnet-win build src/InventarioUce.sln -c Release
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

Comprobar:

- La aplicación abre el formulario por defecto.
- La consola muestra al menos un registro de inicio.
- Se crea un archivo `inventario-YYYYMMDD.log` dentro de `logs`.
- Al cerrar la aplicación, el archivo contiene el registro de inicio y el de finalización.

Para probar el manejo de errores, lanzar una excepción temporal desde un botón o desde el constructor del formulario, comprobar que queda registrada y que se muestra el mensaje, y luego quitar la prueba. No dejar código de prueba en el commit.

## Criterios de aceptación

- [ ] `appsettings.json` existe, se copia a la salida y contiene la cadena de conexión y la sección `Serilog`.
- [ ] La clase `OpcionesAplicacion` existe en `Comun`.
- [ ] La aplicación registra el inicio y el final en consola y en archivo.
- [ ] Los errores no controlados quedan en el log y se muestran al usuario.
- [ ] La aplicación no falla de forma abrupta si falta `appsettings.json`.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Add centralized configuration and logging`
