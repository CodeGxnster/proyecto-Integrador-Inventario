# 201: Entidades del dominio y contratos base de datos

## Objetivo

Definir las seis entidades del negocio en `InventarioUce.Entidades`, las constantes de roles en `InventarioUce.Comun` y las interfaces de repositorio, unidad de trabajo e inicializador de datos. Al terminar, las capas tendrán el lenguaje común necesario para construir el contexto de EF Core y los servicios futuros.

## Contexto

La etapa 100 dejó los cinco proyectos compilando, pero `InventarioUce.Entidades` está vacío y no hay modelos de dominio ni contratos para acceder a tablas.

## Cambios

1. Crear en `InventarioUce.Comun` la carpeta `Seguridad` y la clase estática `RolesUsuario` con las constantes:
   - `Administrador` con el valor `"Administrador"`.
   - `Vendedor` con el valor `"Vendedor"`.

2. Crear en `InventarioUce.Comun` la carpeta `Persistencia` con la interfaz `IInicializadorDatos`:
   - Define el método `void Inicializar();` (o `Task InicializarAsync(CancellationToken cancellationToken = default)` si se usa asíncrono de forma uniforme en la solución). Elegir una convención clara y mantenerla en las etapas siguientes.
   - Permite que `Program.cs` invoque el sembrado inicial sin conocer `AccesoDatos`.

3. Crear en `InventarioUce.Entidades` las seis entidades siguiendo exactamente el modelo de `plan.md`:
   - `Category`: `Id` (`int`), `Name` (`string`, inicializado en `string.Empty`), y colección de navegación `Products` (`ICollection<Product>` inicializada en lista vacía).
   - `Product`: `Id` (`int`), `Name` (`string`), `Price` (`decimal`), `Stock` (`int`), `CategoryId` (`int`), navegación `Category?`, y colección `OrderDetails` (`ICollection<OrderDetail>`).
   - `Customer`: `Id` (`int`), `Name` (`string`), `Document` (`string`), `Email` (`string?`), `Phone` (`string?`), `Address` (`string?`), `IsActive` (`bool` con valor inicial `true`), y colección `Orders` (`ICollection<Order>`).
   - `Order`: `Id` (`int`), `CustomerId` (`int`), `UserId` (`int`), `OrderDate` (`DateTime`), `Total` (`decimal`), navegaciones `Customer?` y `User?`, y colección `OrderDetails` (`ICollection<OrderDetail>`).
   - `OrderDetail`: `Id` (`int`), `OrderId` (`int`), `ProductId` (`int`), `Quantity` (`int`), `UnitPrice` (`decimal`), y navegaciones `Order?` y `Product?`.
   - `User`: `Id` (`int`), `Username` (`string`), `FullName` (`string`), `PasswordHash` (`string`), `Role` (`string`), `IsActive` (`bool` con valor inicial `true`), `CreatedAt` (`DateTime`), y colección `Orders` (`ICollection<Order>`).

4. Crear en `InventarioUce.AccesoDatos` la carpeta `Contratos` con las interfaces:
   - `IRepositorio<T>` (donde `T : class`) con operaciones claras para consultar y modificar entidades:
     - `IQueryable<T> Consultar()` (lectura con `AsNoTracking()` o consultas componibles para filtros y proyecciones).
     - `Task<T?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)`.
     - `Task<IReadOnlyList<T>> ListarAsync(CancellationToken cancellationToken = default)`.
     - `Task AgregarAsync(T entidad, CancellationToken cancellationToken = default)`.
     - `void Actualizar(T entidad)`.
     - `void Eliminar(T entidad)`.
   - `IUnidadDeTrabajo` (hereda de `IDisposable` o `IAsyncDisposable`) con:
     - Acceso al repositorio genérico `IRepositorio<T> Repositorio<T>() where T : class` o repositorios tipados por entidad.
     - `Task<int> GuardarCambiosAsync(CancellationToken cancellationToken = default)`.
     - `Task IniciarTransaccionAsync(CancellationToken cancellationToken = default)`.
     - `Task ConfirmarTransaccionAsync(CancellationToken cancellationToken = default)`.
     - `Task RevertirTransaccionAsync(CancellationToken cancellationToken = default)`.

5. Verificar que `InventarioUce.Entidades` e `InventarioUce.Comun` no agreguen referencias hacia otros proyectos de la solución.

## Verificación

Ejecutar desde la raíz del repositorio:

```bash
dotnet-win build src/InventarioUce.sln -c Release
```

Confirmar que no hay errores de compilación ni referencias circulares entre proyectos.

## Criterios de aceptación

- [ ] Existen las seis entidades en `InventarioUce.Entidades` con todas las propiedades indicadas en `plan.md`.
- [ ] `RolesUsuario` existe en `InventarioUce.Comun.Seguridad`.
- [ ] `IInicializadorDatos` existe en `InventarioUce.Comun.Persistencia`.
- [ ] `IRepositorio<T>` e `IUnidadDeTrabajo` existen en `InventarioUce.AccesoDatos.Contratos` e incluyen soporte de transacciones.
- [ ] `Entidades` y `Comun` no dependen de ningún otro proyecto.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Define domain entities and persistence contracts`

Antes de confirmar, actualizar en `plan.md` el estado de la etapa 200 a `en progreso`. Ese cambio forma parte de este primer commit.
