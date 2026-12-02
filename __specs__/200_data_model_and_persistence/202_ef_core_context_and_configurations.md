# 202: Contexto de EF Core y configuración de tablas

## Objetivo

Instalar Entity Framework Core 10 en `InventarioUce.AccesoDatos`, crear `InventarioDbContext`, configurar cada entidad con Fluent API y dejar lista la fábrica en tiempo de diseño para trabajar con migraciones desde la terminal.

## Contexto

Las entidades y los contratos ya existen. Todavía no hay contexto de base de datos ni mapeo hacia SQL Server.

## Paquetes

Agregar a `InventarioUce.AccesoDatos` los paquetes estables compatibles con `net10.0`:

- `Microsoft.EntityFrameworkCore`
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Design` (con `PrivateAssets="all"` si se usa como herramienta de diseño)

Si `dotnet-win ef` requiere el paquete de diseño en el proyecto de inicio, verificar cuál configuración funciona limpio sin agregar ninguna referencia de proyecto desde `Presentacion` hacia `AccesoDatos`. No instalar `Microsoft.EntityFrameworkCore.SqlServer` en `Presentacion`.

## Cambios

1. Crear en `InventarioUce.AccesoDatos` la carpeta `Contexto` y la clase `InventarioDbContext : DbContext`:
   - Constructor público que recibe `DbContextOptions<InventarioDbContext> options`.
   - Propiedades `DbSet<Category> Categories`, `DbSet<Product> Products`, `DbSet<Customer> Customers`, `DbSet<Order> Orders`, `DbSet<OrderDetail> OrderDetails` y `DbSet<User> Users`.
   - En `OnModelCreating`, aplicar todas las configuraciones del ensamblado con `modelBuilder.ApplyConfigurationsFromAssembly(typeof(InventarioDbContext).Assembly)`.

2. Crear en `InventarioUce.AccesoDatos` la carpeta `Configuraciones` con una clase `IEntityTypeConfiguration<T>` por entidad:
   - `CategoryConfiguration`:
     - Tabla `Categories`, clave primaria `Id`.
     - `Name`: obligatorio, máximo 100, índice único.
   - `ProductConfiguration`:
     - Tabla `Products`, clave primaria `Id`.
     - `Name`: obligatorio, máximo 150.
     - `Price`: tipo `decimal(18,2)`, obligatorio.
     - `Stock`: obligatorio.
     - Relación obligatoria con `Category` mediante `CategoryId` y `DeleteBehavior.Restrict`.
   - `CustomerConfiguration`:
     - Tabla `Customers`, clave primaria `Id`.
     - `Name`: obligatorio, máximo 150.
     - `Document`: obligatorio, máximo 20, índice único.
     - `Email`: opcional, máximo 150.
     - `Phone`: opcional, máximo 20.
     - `Address`: opcional, máximo 250.
     - `IsActive`: obligatorio, valor por defecto `true`.
   - `OrderConfiguration`:
     - Tabla `Orders`, clave primaria `Id`.
     - `OrderDate`: obligatorio.
     - `Total`: tipo `decimal(18,2)`, obligatorio.
     - Relación obligatoria con `Customer` (`CustomerId`) y `User` (`UserId`), ambas con `DeleteBehavior.Restrict`.
   - `OrderDetailConfiguration`:
     - Tabla `OrderDetails`, clave primaria `Id`.
     - `Quantity`: obligatorio.
     - `UnitPrice`: tipo `decimal(18,2)`, obligatorio.
     - Relación obligatoria con `Order` (`OrderId`) y `Product` (`ProductId`). Para evitar borrados accidentales de productos usados, `Product` usa `DeleteBehavior.Restrict`. Para `Order`, elegir `DeleteBehavior.Restrict` o `Cascade` de forma explícita y coherente con el borrado controlado de la etapa 500; si se usa `Restrict`, la etapa 500 eliminará los detalles antes de eliminar la cabecera.
   - `UserConfiguration`:
     - Tabla `Users`, clave primaria `Id`.
     - `Username`: obligatorio, máximo 50, índice único.
     - `FullName`: obligatorio, máximo 150.
     - `PasswordHash`: obligatorio, máximo 500.
     - `Role`: obligatorio, máximo 30.
     - `IsActive`: obligatorio, valor por defecto `true`.
     - `CreatedAt`: obligatorio.

3. Crear en `InventarioUce.AccesoDatos/Contexto` la clase `InventarioDbContextFactory : IDesignTimeDbContextFactory<InventarioDbContext>`:
   - Busca `appsettings.json` en el directorio actual o en `../InventarioUce.Presentacion/appsettings.json` para leer `ConnectionStrings:InventarioUce`.
   - Si no encuentra el archivo, usa la cadena por defecto hacia `localhost\SQLEXPRESS` y `InventarioUceDb` con autenticación integrada.
   - Permite ejecutar `dotnet-win ef` directamente sobre `src/InventarioUce.AccesoDatos` sin depender de herramientas gráficas.

## Verificación

Ejecutar desde la raíz del repositorio:

```bash
dotnet-win build src/InventarioUce.sln -c Release
```

Confirmar que `dotnet-win ef` reconoce el contexto:

```bash
dotnet-win ef dbcontext info --project src/InventarioUce.AccesoDatos/InventarioUce.AccesoDatos.csproj
```

Si la herramienta global `dotnet-ef` no está instalada en el entorno Windows, anotarlo o instalarla con `dotnet-win tool install --global dotnet-ef` antes de probar.

## Criterios de aceptación

- [ ] EF Core 10 y el proveedor de SQL Server están instalados en `InventarioUce.AccesoDatos`.
- [ ] `InventarioDbContext` expone los seis `DbSet`.
- [ ] Cada entidad tiene su clase de configuración con longitudes, precisiones decimales, índices únicos y restricciones de borrado.
- [ ] `InventarioDbContextFactory` permite que `dotnet-win ef dbcontext info` funcione sin errores.
- [ ] `Presentacion` no referencia `AccesoDatos`.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Configure EF Core DbContext and entity mappings`
