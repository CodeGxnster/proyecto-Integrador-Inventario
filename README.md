# Inventario UCE

Aplicación de escritorio para administrar el inventario de un negocio pequeño. Permite iniciar sesión, consultar un panel general, gestionar categorías y productos, Registrar clientes y trabajar con pedidos maestro-detalle, descontando existencias de forma transaccional.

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
- .NET 10 SDK instalado en el host Windows.
- SQL Server Express escuchando en `localhost\SQLEXPRESS`.
- WSL2 para editar el proyecto y ejecutar los comandos.
- Los comandos `dotnet-win` y `sqlexpress` disponibles en el PATH.

No se necesita Visual Studio ni SQL Server Management Studio.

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

## Preparar la base de datos

Ejecutar desde la raíz del repositorio:

```bash
sqlexpress run -d master database/crear_base.sql
dotnet-win ef database update --project src/InventarioUce.AccesoDatos/InventarioUce.AccesoDatos.csproj
```

El primer comando crea `InventarioUceDb` si no existe. El segundo aplica las migraciones y crea las tablas del sistema.

Verificar la base:

```bash
sqlexpress query -d master "SELECT name FROM sys.databases WHERE name = 'InventarioUceDb'"
sqlexpress tables -d InventarioUceDb
```

## Compilar, ejecutar y publicar

```bash
dotnet-win build src/InventarioUce.sln -c Release
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

Para ejecutar una compilación ya construida:

```bash
dotnet-win run --no-build -c Release --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

Para generar la publicación:

```bash
dotnet-win publish src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj -c Release -o publish
```

La publicación queda en `publish/InventarioUce.Presentacion.exe`. La carpeta `publish` está excluida del control de versiones.

## Configuración

La configuración vive en `src/InventarioUce.Presentacion/appsettings.json` y se copia a la salida al compilar.

- `ConnectionStrings:InventarioUce`: cadena de conexión a SQL Server. Usa autenticación de Windows.
- `Aplicacion:Nombre`: nombre que se muestra en la ventana.
- `Aplicacion:Version`: versión de la aplicación.
- `Aplicacion:Entorno`: entorno de trabajo.
- `Inventario:UmbralExistenciaBajo`: existencia por debajo de la cual se marca un producto con alerta. Valor inicial: 5.
- `Serilog`: niveles y destinos del registro.

Si se modifica el archivo, hay que volver a compilar o publicar para actualizar la copia de salida.

## Usuarios de prueba

- `admin` / `Admin123*`, rol `Administrador`.
- `vendedor` / `Vendedor123*`, rol `Vendedor`.

El administrador puede crear, editar y eliminar en todos los módulos. El vendedor puede consultar el catálogo, gestionar clientes y registrar o editar pedidos, pero no puede modificar el catálogo ni eliminar pedidos.

Estas contraseñas son solo para pruebas. En un entorno real deben cambiarse y no deben quedar en el repositorio.

## Uso de la aplicación

- Inicio de sesión: al abrir la aplicación se solicita usuario y contraseña. El cierre de sesión vuelve al formulario de acceso.
- Panel de resumen: muestra productos registrados, productos con existencia baja, pedidos registrados y ventas del día. Se actualiza al regresar de un módulo o con el botón `Actualizar resumen`.
- Categorías: alta, edición, consulta y eliminación. No se permite repetir el nombre ni eliminar una categoría con productos.
- Productos: alta, edición, consulta, búsqueda por nombre y categoría, ajuste de existencia y eliminación. Los productos con existencia baja se resaltan.
- Clientes: alta, edición, búsqueda por nombre o documento y eliminación. Si el cliente tiene pedidos, se desactiva para conservar el historial.
- Pedidos: búsqueda por cliente y fechas, creación y edición maestro-detalle, cálculo automático del total y control de existencias. Solo el administrador puede eliminar pedidos.

## Registro de eventos

Los registros se escriben en consola y en un archivo diario dentro de `logs`, por ejemplo `logs/inventario-20261202.log`. La carpeta está excluida del control de versiones. No se registran contraseñas.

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
- Etapa 600, integración y entrega: en verificación final.

El detalle de cada etapa está en `__specs__/plan.md`. Las decisiones pendientes y los problemas conocidos se anotan en `__specs__/deuda_tecnica.md`.

## Notas de entorno

- No se usan herramientas gráficas de base de datos. Las consultas se hacen con `sqlexpress` o `sqlcmd`.
- Los proyectos que apuntan a `net10.0-windows` se compilan con `dotnet-win`, no con el `dotnet` de Linux.
- La aplicación avisa con un mensaje claro si la base de datos no está disponible y no se cierra de forma abrupta.
- Los formularios usan un tema oscuro compartido definido en `src/InventarioUce.Presentacion/TemaVisual.cs`.
