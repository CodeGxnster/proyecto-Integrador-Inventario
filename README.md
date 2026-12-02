# Inventario UCE

Aplicación de escritorio para administrar el inventario de un negocio pequeño. Permite iniciar sesión, consultar un panel general, gestionar categorías y productos, registrar clientes y trabajar con pedidos maestro-detalle, descontando existencias de forma transaccional.

La interfaz usa un tema oscuro sencillo, con barra lateral de navegación, tarjetas de resumen y formularios de trabajo.

## Tecnologías

- C# sobre .NET 10.
- Windows Forms con `net10.0-windows`.
- Entity Framework Core 10 con SQL Server Express.
- Inyección de dependencias con Microsoft.Extensions.DependencyInjection.
- Configuración con `appsettings.json` y Microsoft.Extensions.Configuration.
- Validaciones con FluentValidation.
- Registro de eventos con Serilog en consola y archivo diario.

## Requisitos previos

- Windows 10 u 11.
- SDK de .NET 10.
- Visual Studio 2026, o la versión de Visual Studio compatible con .NET 10, con la carga de trabajo `Desarrollo de escritorio de .NET`.
- SQL Server Express instalado y escuchando en `localhost\SQLEXPRESS`.
- SQL Server Management Studio, opcional pero recomendado para administrar la base de datos.

## Abrir y ejecutar desde Visual Studio

1. Abrir `src/InventarioUce.sln` con Visual Studio.
2. Esperar a que Visual Studio restaure los paquetes NuGet.
3. En el Explorador de soluciones, hacer clic derecho sobre `InventarioUce.Presentacion` y elegir `Establecer como proyecto de inicio`.
4. Revisar la cadena de conexión en `src/InventarioUce.Presentacion/appsettings.json`.
5. Presionar `F5` para compilar y ejecutar.

La ventana de acceso se abre en el escritorio de Windows.

## Usuarios de prueba

La aplicación crea estos usuarios la primera vez que arranca, si todavía no existen:

| Usuario | Contraseña | Rol |
| --- | --- | --- |
| `admin` | `Admin123*` | Administrador |
| `vendedor` | `Vendedor123*` | Vendedor |

El administrador puede crear, editar y eliminar en todos los módulos. El vendedor puede consultar el catálogo, gestionar clientes y registrar o editar pedidos, pero no puede modificar el catálogo ni eliminar pedidos.

Estas contraseñas son solo para pruebas. En un entorno real deben cambiarse antes de usar la aplicación.

## Preparar la base de datos

La base se llama `InventarioUceDb` y usa autenticación de Windows.

### Opción 1: SQL Server Management Studio

1. Abrir SQL Server Management Studio.
2. Conectarse a `localhost\SQLEXPRESS` con autenticación de Windows.
3. Abrir el archivo `database/crear_base.sql` y ejecutarlo. El script crea la base si no existe.
4. Aplicar las migraciones de Entity Framework Core.

Desde la Consola del Administrador de paquetes de Visual Studio:

```powershell
Update-Database -Project InventarioUce.AccesoDatos -StartupProject InventarioUce.AccesoDatos
```

Si la consola indica que el comando no existe, instalar la herramienta de Entity Framework Core:

```powershell
dotnet tool install --global dotnet-ef
```

Y aplicar las migraciones desde la terminal:

```bash
dotnet ef database update --project src/InventarioUce.AccesoDatos/InventarioUce.AccesoDatos.csproj --startup-project src/InventarioUce.AccesoDatos/InventarioUce.AccesoDatos.csproj
```

### Opción 2: línea de comandos con sqlcmd

```bash
sqlcmd -S localhost\SQLEXPRESS -E -C -i database/crear_base.sql
dotnet ef database update --project src/InventarioUce.AccesoDatos/InventarioUce.AccesoDatos.csproj --startup-project src/InventarioUce.AccesoDatos/InventarioUce.AccesoDatos.csproj
```

Verificar que la base y las tablas existan:

```bash
sqlcmd -S localhost\SQLEXPRESS -E -C -d InventarioUceDb -Q "SELECT name FROM sys.tables ORDER BY name"
```

## Compilar, ejecutar y publicar

Desde la raíz del repositorio:

```bash
dotnet restore src/InventarioUce.sln
dotnet build src/InventarioUce.sln -c Release
dotnet run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

Para generar la publicación:

```bash
dotnet publish src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj -c Release -o publish
```

La publicación queda en `publish/InventarioUce.Presentacion.exe`. La carpeta `publish` está excluida del control de versiones.

## Configuración

La configuración vive en `src/InventarioUce.Presentacion/appsettings.json` y se copia a la carpeta de salida al compilar o publicar.

- `ConnectionStrings:InventarioUce`: cadena de conexión a SQL Server. Usa autenticación de Windows.
- `Aplicacion:Nombre`: nombre que se muestra en la ventana.
- `Aplicacion:Version`: versión de la aplicación.
- `Aplicacion:Entorno`: entorno de trabajo.
- `Inventario:UmbralExistenciaBajo`: existencia por debajo de la cual se marca un producto con alerta. Valor inicial: 5.
- `Serilog`: niveles y destinos del registro.

Si se modifica el archivo, hay que volver a compilar o publicar para actualizar la copia de salida.

## Uso de la aplicación

- Inicio de sesión: al abrir la aplicación se solicita usuario y contraseña. El cierre de sesión vuelve al formulario de acceso.
- Panel de resumen: muestra productos registrados, productos con existencia baja, pedidos registrados y ventas del día. Se actualiza al regresar de un módulo o con el botón `Actualizar resumen`.
- Categorías: alta, edición, consulta y eliminación. No se permite repetir el nombre ni eliminar una categoría con productos.
- Productos: alta, edición, consulta, búsqueda por nombre y categoría, ajuste de existencia y eliminación. Los productos con existencia baja se resaltan.
- Clientes: alta, edición, búsqueda por nombre o documento y eliminación. Si el cliente tiene pedidos, se desactiva para conservar el historial.
- Pedidos: búsqueda por cliente y fechas, creación y edición maestro-detalle, cálculo automático del total y control de existencias. Solo el administrador puede eliminar pedidos.

## Registro de eventos

Los registros se escriben en consola y en un archivo diario dentro de `logs`, por ejemplo `logs/inventario-20261202.log`. La carpeta está excluida del control de versiones. No se registran contraseñas.

## Estructura del repositorio

- `src/InventarioUce.sln`: solución principal.
- `src/InventarioUce.Comun`: contratos compartidos, opciones, resultados y seguridad.
- `src/InventarioUce.Entidades`: entidades del dominio y DTOs.
- `src/InventarioUce.AccesoDatos`: contexto de EF Core, configuraciones, migraciones, repositorios, unidad de trabajo y sembradores.
- `src/InventarioUce.LogicaNegocio`: servicios, validadores, reglas de negocio y registro de dependencias.
- `src/InventarioUce.Presentacion`: formularios Windows Forms, tema visual y punto de arranque.
- `database/crear_base.sql`: script que crea la base de datos vacía.
- `__specs__`: plan del proyecto, especificaciones y deuda técnica.
- `global.json`: versión del SDK fijada para el repositorio.
- `publish`: carpeta local de publicación Release, excluida de Git.

## Reglas de dependencia

- `Comun` no depende de otros proyectos.
- `Entidades` no depende de otros proyectos.
- `AccesoDatos` depende de `Comun` y `Entidades`.
- `LogicaNegocio` depende de `Comun`, `Entidades` y `AccesoDatos`.
- `Presentacion` depende de `Comun`, `Entidades` y `LogicaNegocio`.
- `Presentacion` no referencia `AccesoDatos` de forma directa. La infraestructura se registra desde `LogicaNegocio`.

## Estado del proyecto

- Etapa 100, arquitectura y configuración: terminada.
- Etapa 200, modelo de datos y persistencia: terminada.
- Etapa 300, autenticación y autorización: terminada.
- Etapa 400, gestión de categorías y productos: terminada.
- Etapa 500, clientes y pedidos con detalle: terminada.
- Etapa 600, integración y entrega: terminada.

El detalle de cada etapa está en `__specs__/plan.md`. Las decisiones pendientes y los problemas conocidos se anotan en `__specs__/deuda_tecnica.md`.

## Notas

- La aplicación avisa con un mensaje claro si la base de datos no está disponible y no se cierra de forma abrupta.
- Los formularios usan un tema oscuro compartido definido en `src/InventarioUce.Presentacion/TemaVisual.cs`.
- Si se cambia el puerto o el nombre de la instancia de SQL Server, ajustar `ConnectionStrings:InventarioUce`.
