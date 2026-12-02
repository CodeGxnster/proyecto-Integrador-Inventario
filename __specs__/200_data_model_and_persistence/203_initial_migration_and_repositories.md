# 203: Migración inicial, repositorios y unidad de trabajo

## Objetivo

Generar y aplicar la migración inicial sobre `InventarioUceDb`, implementar el repositorio genérico y la unidad de trabajo, y registrarlos en `RegistroDependencias` para que queden disponibles por inyección de dependencias.

## Contexto

`InventarioDbContext` y las configuraciones ya compilan, pero la base de datos `InventarioUceDb` todavía está vacía y no existen implementaciones de `IRepositorio<T>` ni `IUnidadDeTrabajo`.

## Cambios

1. Asegurar que `InventarioUceDb` existe ejecutando el script de la etapa 100 si hace falta:

```bash
sqlexpress run -d master database/crear_base.sql
```

2. Generar la migración inicial dentro de `InventarioUce.AccesoDatos/Migraciones`:

```bash
dotnet-win ef migrations add InitialCreate --project src/InventarioUce.AccesoDatos/InventarioUce.AccesoDatos.csproj --output-dir Migraciones
```

3. Revisar la migración generada para confirmar que crea las seis tablas (`Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`, `Users`), sus índices únicos y sus claves foráneas sin advertencias de precisión decimal.

4. Aplicar la migración sobre `InventarioUceDb`:

```bash
dotnet-win ef database update --project src/InventarioUce.AccesoDatos/InventarioUce.AccesoDatos.csproj
```

5. Crear en `InventarioUce.AccesoDatos` la carpeta `Repositorios` con:
   - `Repositorio<T> : IRepositorio<T>`: implementa consultas (`AsNoTracking()` en lectura general o método `Consultar()`), búsqueda por id, listado, inserción, actualización y eliminación usando `DbSet<T>`.
   - `UnidadDeTrabajo : IUnidadDeTrabajo`: administra una instancia de `InventarioDbContext`, cachea o entrega instancias de `IRepositorio<T>`, ejecuta `SaveChangesAsync`, y maneja una transacción explícita (`IDbContextTransaction`) con `IniciarTransaccionAsync`, `ConfirmarTransaccionAsync` y `RevertirTransaccionAsync` protegiendo el caso de transacciones nulas o errores durante el cierre.

6. Actualizar `InventarioUce.LogicaNegocio/Extensiones/RegistroDependencias.cs`:
   - Agregar `AddDbContext<InventarioDbContext>(opciones => opciones.UseSqlServer(cadenaConexion))`.
   - Registrar `IRepositorio<>` con `Repositorio<>` en alcance `Scoped`.
   - Registrar `IUnidadDeTrabajo` con `UnidadDeTrabajo` en alcance `Scoped`.
   - Mantener `IComprobadorConexion` como `Singleton` tal como se definió en la etapa 100.

## Verificación

Comprobar la compilación y las tablas creadas en SQL Server:

```bash
dotnet-win build src/InventarioUce.sln -c Release
sqlexpress tables -d InventarioUceDb
sqlexpress schema -d InventarioUceDb -t Products
sqlexpress schema -d InventarioUceDb -t Orders
sqlexpress schema -d InventarioUceDb -t Users
```

Confirmar que aparecen las seis tablas del dominio además de `__EFMigrationsHistory`.

## Criterios de aceptación

- [ ] La carpeta `Migraciones` contiene la migración inicial `InitialCreate`.
- [ ] `dotnet-win ef database update` termina sin errores.
- [ ] `sqlexpress tables -d InventarioUceDb` muestra las seis tablas del dominio.
- [ ] `Repositorio<T>` y `UnidadDeTrabajo` están implementados y soportan transacciones explícitas.
- [ ] `RegistroDependencias.AgregarInventario` registra `InventarioDbContext`, `IRepositorio<>` y `IUnidadDeTrabajo`.
- [ ] `Presentacion` no referencia `AccesoDatos`.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Add initial migration, generic repository, and unit of work`
