# 104: Base de datos y comprobación de conexión

## Objetivo

Crear el script que prepara la base de datos vacía y agregar una comprobación de conexión al arranque. Al terminar, la aplicación debe avisar con claridad si SQL Server no responde o si la base de datos no existe.

## Contexto

La ventana principal y la inyección de dependencias ya funcionan. Todavía no hay acceso a datos ni tablas.

## Cambios

1. Crear `database/crear_base.sql`:

```sql
IF DB_ID(N'InventarioUceDb') IS NULL
BEGIN
    PRINT 'Creando la base de datos InventarioUceDb.';
    CREATE DATABASE InventarioUceDb;
END
ELSE
BEGIN
    PRINT 'La base de datos InventarioUceDb ya existe.';
END
GO
```

El script debe poder ejecutarse varias veces sin errores.

2. Agregar el paquete `Microsoft.Data.SqlClient` a `InventarioUce.AccesoDatos`, con la versión estable más reciente compatible con `net10.0`.

3. Crear en `InventarioUce.Comun` la carpeta `Conexion` con:

- `ResultadoConexion`: un registro con dos propiedades, `Exito` de tipo `bool` y `Mensaje` de tipo `string`.
- `IComprobadorConexion`: una interfaz con el método `ResultadoConexion Verificar();`.

4. Crear en `InventarioUce.AccesoDatos` la carpeta `Conexion` y la clase `ComprobadorConexionSql`:

- Implementa `IComprobadorConexion`.
- Recibe la cadena de conexión por constructor.
- Abre una conexión con `Microsoft.Data.SqlClient`.
- Ejecuta `SELECT DB_NAME();` para confirmar que la base responde.
- Devuelve un resultado exitoso con el nombre de la base.
- Si hay un error de SQL Server, devuelve un resultado fallido con un mensaje en español que explique qué revisar: servicio iniciado, nombre del servidor, base creada y permisos.
- No lanza excepciones hacia la interfaz.

5. Agregar a `InventarioUce.LogicaNegocio` el paquete `Microsoft.Extensions.DependencyInjection.Abstractions`.

6. Crear en `InventarioUce.LogicaNegocio` la carpeta `Extensiones` y la clase `RegistroDependencias` con el método de extensión:

```csharp
public static IServiceCollection AgregarInventario(
    this IServiceCollection servicios,
    string cadenaConexion)
```

Por ahora registra `IComprobadorConexion` como instancia única usando `ComprobadorConexionSql`. Las etapas siguientes agregan aquí el contexto, los repositorios y los servicios.

7. En `Program.cs`:

- Leer `ConnectionStrings:InventarioUce`.
- Si la cadena está vacía, mostrar un mensaje claro y terminar.
- Llamar a `servicios.AgregarInventario(cadenaConexion)` antes de construir el proveedor.
- Después de construir el proveedor, resolver `IComprobadorConexion` y ejecutar la comprobación antes de abrir la ventana principal.
- Si la comprobación falla, registrar el error, mostrar un `MessageBox` con el mensaje y la indicación de ejecutar `database/crear_base.sql`, y terminar de forma ordenada.
- Si la comprobación pasa, registrar el nombre de la base y abrir la ventana principal.

8. En `FrmPrincipal`:

- Agregar la opción `Ayuda > Estado de la base de datos`.
- Recibir `IComprobadorConexion` por constructor.
- Al elegir la opción, ejecutar la comprobación y mostrar el resultado en un cuadro de diálogo.

## Verificación

Crear la base de datos:

```bash
sqlexpress run -d master database/crear_base.sql
sqlexpress run -d master database/crear_base.sql
sqlexpress query -d master "SELECT name FROM sys.databases WHERE name = 'InventarioUceDb'"
```

La segunda ejecución no debe fallar y la consulta debe devolver una fila.

Compilar y ejecutar:

```bash
dotnet-win build src/InventarioUce.sln -c Release
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

Comprobar:

- La aplicación abre normalmente con la base creada.
- El log registra el nombre de la base al iniciar.
- `Ayuda > Estado de la base de datos` muestra un mensaje de éxito.

Probar el camino de error:

- Cambiar temporalmente la cadena de conexión a una base inexistente, por ejemplo `Database=InventarioInexistente`, y con `Connect Timeout=2`.
- Ejecutar la aplicación.
- Confirmar que muestra un mensaje claro y que no se cierra de golpe ni deja una excepción sin controlar.
- Restaurar la cadena original antes del commit.

## Criterios de aceptación

- [ ] `database/crear_base.sql` crea la base si no existe y es idempotente.
- [ ] `IComprobadorConexion` y `ComprobadorConexionSql` existen y respetan las capas.
- [ ] `Presentacion` no referencia `AccesoDatos`.
- [ ] La comprobación se ejecuta al iniciar.
- [ ] El error de conexión se muestra en español y queda en el log.
- [ ] La opción de menú de estado de la base de datos funciona.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Add database bootstrap and startup connection check`
