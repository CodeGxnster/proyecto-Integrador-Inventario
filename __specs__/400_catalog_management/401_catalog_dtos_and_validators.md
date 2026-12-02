# 401: Opciones de inventario, DTOs y validadores de catálogo

## Objetivo

Agregar la configuración del umbral de existencia baja, definir los DTOs de categorías y productos y crear sus validadores con FluentValidation. Al terminar, las reglas de forma y rango de los datos de catálogo quedarán centralizadas y listas para usarse desde los servicios.

## Contexto

La autenticación y la tabla de categorías y productos ya existen. Todavía no hay objetos de transferencia para separar la presentación de las entidades ni validadores de negocio para el catálogo.

## Cambios

1. Crear en `InventarioUce.Comun/Configuracion` la clase `OpcionesInventario`:
   - Constante `Seccion` con el valor `"Inventario"`.
   - Propiedad `int UmbralExistenciaBajo` con valor por defecto `5`.

2. Actualizar `src/InventarioUce.Presentacion/appsettings.json` para incluir la sección:

```json
"Inventario": {
  "UmbralExistenciaBajo": 5
}
```

   - En `Program.cs`, registrar `servicios.Configure<OpcionesInventario>(configuracion.GetSection(OpcionesInventario.Seccion))`.

3. Crear en `InventarioUce.Entidades/Dtos` los DTOs del catálogo:
   - `CategoriaDto`: `Id` (`int`), `Name` (`string`), `CantidadProductos` (`int`).
   - `GuardarCategoriaDto`: `Id` (`int`, `0` al crear), `Name` (`string`).
   - `ProductoDto`: `Id` (`int`), `Name` (`string`), `Price` (`decimal`), `Stock` (`int`), `CategoryId` (`int`), `CategoryName` (`string`), `StockBajo` (`bool`).
   - `GuardarProductoDto`: `Id` (`int`, `0` al crear), `Name` (`string`), `Price` (`decimal`), `Stock` (`int`), `CategoryId` (`int`).
   - `FiltroProductoDto`: `TextoBusqueda` (`string?`), `CategoryId` (`int?`).
   - `AjusteStockDto`: `ProductId` (`int`), `NuevoStock` (`int`).

4. Crear en `InventarioUce.LogicaNegocio/Validadores` los validadores `FluentValidation` con mensajes claros en español:
   - `GuardarCategoriaValidator : AbstractValidator<GuardarCategoriaDto>`:
     - `Name` obligatorio (luego de recortar espacios), máximo 100 caracteres.
   - `GuardarProductoValidator : AbstractValidator<GuardarProductoDto>`:
     - `Name` obligatorio, máximo 150 caracteres.
     - `Price` mayor que `0`.
     - `Stock` mayor o igual que `0`.
     - `CategoryId` mayor que `0`.
   - `AjusteStockValidator : AbstractValidator<AjusteStockDto>`:
     - `ProductId` mayor que `0`.
     - `NuevoStock` mayor o igual que `0`.

5. Registrar los validadores en `RegistroDependencias.AgregarInventario`.

## Verificación

Ejecutar desde la raíz del repositorio:

```bash
dotnet-win build src/InventarioUce.sln -c Release
```

Confirmar que `appsettings.json` mantiene el formato JSON válido y se copia a la salida al compilar.

## Criterios de aceptación

- [ ] `OpcionesInventario` existe en `InventarioUce.Comun.Configuracion` y está enlazada desde `appsettings.json`.
- [ ] Todos los DTOs del catálogo existen en `InventarioUce.Entidades.Dtos`.
- [ ] Los validadores de categoría, producto y ajuste de stock existen en `InventarioUce.LogicaNegocio.Validadores` y están registrados en DI.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Add catalog DTOs, inventory options, and validators`

Antes de confirmar, actualizar en `plan.md` el estado de la etapa 400 a `en progreso`. Ese cambio forma parte de este primer commit.
