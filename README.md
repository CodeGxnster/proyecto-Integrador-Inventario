# Inventario UCE

Aplicación de escritorio para administrar el inventario de un negocio pequeño. Permite gestionar categorías y productos, registrar clientes y pedidos con varias líneas, controlar las existencias y restringir el acceso según el rol del usuario.

Esta primera etapa deja la base del proyecto: la solución, las capas, la configuración, el registro de eventos y la comprobación de conexión con SQL Server. Los módulos funcionales se agregan en las etapas siguientes.

## Tecnologías

- C# sobre .NET 10.
- Windows Forms con `net10.0-windows`.
- Entity Framework Core 10 en la etapa de persistencia.
- SQL Server Express.
- Inyección de dependencias de Microsoft.
- Configuración con `appsettings.json`.
- Registro de eventos con Serilog.
- Validaciones con FluentValidation en las etapas de negocio.

## Requisitos previos

- Windows 10 u 11.
- .NET 10 SDK instalado en el host Windows.
- SQL Server Express escuchando en `localhost\SQLEXPRESS`.
- WSL2 para editar y ejecutar los comandos del proyecto.
- Los comandos `dotnet-win` y `sqlexpress` disponibles en el PATH.

No se necesita Visual Studio ni SQL Server Management Studio.

## Estructura del repositorio

- `src/InventarioUce.sln`: solución principal.
- `src/InventarioUce.Comun`: contratos compartidos, opciones de configuración y utilidades sin dependencias de negocio.
- `src/InventarioUce.Entidades`: entidades del dominio y DTOs.
- `src/InventarioUce.AccesoDatos`: acceso a datos, contexto de EF Core y repositorios.
- `src/InventarioUce.LogicaNegocio`: servicios, validadores y reglas de negocio.
- `src/InventarioUce.Presentacion`: formularios Windows Forms y punto de arranque.
- `database/crear_base.sql`: script que crea la base de datos vacía.
- `__specs__`: plan del proyecto y especificaciones por etapa.
- `global.json`: versión del SDK fijada para el repositorio.

## Preparar la base de datos

Ejecutar desde la raíz del repositorio:

```bash
sqlexpress run -d master database/crear_base.sql
```

El script crea la base `InventarioUceDb` si no existe. Se puede ejecutar varias veces sin errores.

Verificar que la base existe:

```bash
sqlexpress query -d master "SELECT name FROM sys.databases WHERE name = 'InventarioUceDb'"
```

## Compilar y ejecutar

```bash
dotnet-win build src/InventarioUce.sln -c Release
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

La ventana principal se abre en el escritorio de Windows. El menú `Ayuda > Estado de la base de datos` permite comprobar la conexión en cualquier momento.

Para ejecutar una compilación ya construida:

```bash
dotnet-win run --no-build -c Release --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

## Configuración

La configuración vive en `src/InventarioUce.Presentacion/appsettings.json` y se copia a la carpeta de salida al compilar.

- `ConnectionStrings:InventarioUce`: cadena de conexión a SQL Server. Usa autenticación de Windows, por eso no contiene una contraseña.
- `Aplicacion:Nombre`: nombre que se muestra en la ventana y en los diálogos.
- `Aplicacion:Version`: versión de la aplicación.
- `Aplicacion:Entorno`: entorno de trabajo.
- `Serilog`: niveles y destinos del registro.

Si se modifica el archivo, hay que volver a compilar para que la copia de salida se actualice.

## Registro de eventos

Los registros se escriben en consola y en un archivo diario dentro de `logs`, por ejemplo `logs/inventario-20261202.log`. La carpeta está excluida del control de versiones.

## Reglas de dependencia

- `Comun` no depende de otros proyectos.
- `Entidades` no depende de otros proyectos.
- `AccesoDatos` depende de `Comun` y `Entidades`.
- `LogicaNegocio` depende de `Comun`, `Entidades` y `AccesoDatos`.
- `Presentacion` depende de `Comun`, `Entidades` y `LogicaNegocio`.
- `Presentacion` no referencia `AccesoDatos` de forma directa. La infraestructura se registra desde `LogicaNegocio`.

## Estado del proyecto

- Etapa 100, arquitectura y configuración: terminada.
- Etapa 200, modelo de datos y persistencia: pendiente.
- Etapa 300, autenticación y autorización: pendiente.
- Etapa 400, gestión de categorías y productos: pendiente.
- Etapa 500, clientes y pedidos con detalle: pendiente.
- Etapa 600, integración y entrega: pendiente.

El detalle de cada etapa está en `__specs__/plan.md`. Las decisiones pendientes y los problemas conocidos se anotan en `__specs__/deuda_tecnica.md`.

## Notas de entorno

- No se usan herramientas gráficas de base de datos. Las consultas se hacen con `sqlexpress` o `sqlcmd`.
- Los proyectos que apuntan a `net10.0-windows` se compilan con `dotnet-win`, no con el `dotnet` de Linux.
- La aplicación avisa con un mensaje claro si la base de datos no está disponible y no se cierra de forma abrupta.
