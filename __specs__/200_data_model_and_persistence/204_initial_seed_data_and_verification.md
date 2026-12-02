# 204: Datos iniciales de prueba y verificación en base de datos

## Objetivo

Crear un sembrador inicial de categorías, productos y clientes para probar el sistema desde el primer arranque, integrarlo en el inicio de la aplicación sin duplicar filas y verificar su funcionamiento con `sqlexpress`.

## Contexto

Las tablas ya existen en `InventarioUceDb`, pero están vacías. La aplicación todavía no carga datos de ejemplo ni verifica el contexto de EF Core al arrancar.

## Cambios

1. Crear en `InventarioUce.AccesoDatos` la carpeta `Semillas` y la clase `SembradorDatosIniciales : IInicializadorDatos`:
   - Recibe `InventarioDbContext` por constructor.
   - Ejecuta la carga inicial dentro de una comprobación idempotente:
     - Si `Categories` está vacío, inserta al menos tres categorías representativas (por ejemplo: `Computación`, `Periféricos`, `Redes`).
     - Si `Products` está vacío, inserta al menos seis productos asociados a esas categorías, con precios mayores a cero y existencias variadas (incluyendo al menos un producto con existencia menor a 5 para facilitar pruebas futuras de alerta).
     - Si `Customers` está vacío, inserta al menos tres clientes activos con documentos únicos, correos y teléfonos válidos.
   - Guarda los cambios y no duplica datos si las tablas ya tienen filas.

2. Registrar `IInicializadorDatos` con `SembradorDatosIniciales` como `Scoped` en `RegistroDependencias.AgregarInventario`.

3. Actualizar `Program.cs` en `InventarioUce.Presentacion`:
   - Después de comprobar que la conexión SQL responde, crear un scope de servicios (`using var alcance = proveedor.CreateScope();`).
   - Resolver `IInicializadorDatos` y ejecutar el sembrado inicial.
   - Registrar en el log que los datos iniciales fueron verificados o cargados correctamente.
   - Si ocurre algún error durante la inicialización de la base de datos (por ejemplo, migración pendiente), registrarlo en Serilog, mostrar un `MessageBox` claro en español y terminar de forma ordenada sin excepción sin controlar.

## Verificación

Compilar y ejecutar la aplicación dos veces seguidas para comprobar la idempotencia:

```bash
dotnet-win build src/InventarioUce.sln -c Release
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

Consultar los registros con `sqlexpress`:

```bash
sqlexpress tables -d InventarioUceDb
sqlexpress query -d InventarioUceDb "SELECT Id, Name FROM Categories"
sqlexpress query -d InventarioUceDb "SELECT Id, Name, Price, Stock, CategoryId FROM Products"
sqlexpress query -d InventarioUceDb "SELECT Id, Name, Document, IsActive FROM Customers"
```

Confirmar que las filas no se duplicaron en la segunda ejecución.

## Criterios de aceptación

- [ ] `SembradorDatosIniciales` implementa `IInicializadorDatos` y está registrado en `RegistroDependencias`.
- [ ] Al arrancar la aplicación con la base migrada, se insertan categorías, productos y clientes de prueba.
- [ ] Ejecutar la aplicación dos veces no duplica registros.
- [ ] `Program.cs` maneja errores de inicialización sin cerrarse de forma abrupta.
- [ ] Las consultas con `sqlexpress` muestran los registros esperados.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Seed initial catalog and customer data on startup`
