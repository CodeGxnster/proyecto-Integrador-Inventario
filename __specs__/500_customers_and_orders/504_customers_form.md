# 504: Formulario de gestión de clientes

## Objetivo

Crear el formulario `FrmClientes` en `InventarioUce.Presentacion` para listar, buscar, registrar, consultar, modificar y eliminar o desactivar clientes, y conectarlo desde `FrmPrincipal`.

## Contexto

`IServicioClientes` ya implementa el CRUD y la desactivación automática cuando el cliente tiene pedidos. Falta la pantalla de Windows Forms para operarlo.

## Cambios

1. Crear `src/InventarioUce.Presentacion/Formularios/FrmClientes.cs` (y su `.Designer.cs`):
   - Recibe `IServicioClientes` por constructor.
   - Barra de búsqueda arriba por nombre o documento, con botones `Buscar` y `Limpiar`.
   - Grilla (`DataGridView`) con columnas en español: código, nombre, documento, correo, teléfono, dirección, estado (`Activo` / `Inactivo`) y si tiene historial de pedidos.
   - Resaltar visualmente de forma sutil los clientes inactivos para distinguirlos rápido.
   - Campos de edición: nombre, documento, correo, teléfono, dirección y casilla `Activo` (para permitir consultar o reactivar un cliente si fuera necesario).
   - Botones `Nuevo`, `Guardar`, `Eliminar`, `Cerrar`.
   - Al elegir `Eliminar`, pedir confirmación con `MessageBox` explicando que si el cliente tiene pedidos se desactivará para conservar su historial.
   - Mostrar el mensaje devuelto por `ResultadoOperacion` (tanto éxito/desactivación como errores de documento duplicado o validación).

2. Actualizar `Program.cs` y `FrmPrincipal`:
   - Registrar `FrmClientes` como transitorio en `Program.cs`.
   - Agregar en `FrmPrincipal` el menú `Ventas` (o `Operaciones`) con la opción `Clientes` y abrir `FrmClientes` sin referenciar `AccesoDatos`.

## Verificación

```bash
dotnet-win build src/InventarioUce.sln -c Release
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

Comprobar:

- Tanto `admin` como `vendedor` pueden abrir `Clientes`.
- Crear un cliente nuevo, editarlo y buscarlo por nombre y por documento.
- Intentar registrar un documento repetido y verificar el mensaje de error.
- Eliminar un cliente sin pedidos y verificar que desaparece de la lista.

## Criterios de aceptación

- [ ] `FrmClientes` existe, se abre desde `FrmPrincipal` y funciona para `Administrador` y `Vendedor`.
- [ ] Permite listar, buscar, crear, modificar y eliminar clientes con mensajes claros.
- [ ] Muestra claramente el estado activo o inactivo de cada cliente.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Add customer management form`
