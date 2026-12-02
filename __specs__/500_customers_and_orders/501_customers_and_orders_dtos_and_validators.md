# 501: DTOs y validadores de clientes y pedidos

## Objetivo

Definir los objetos de transferencia de clientes, pedidos y líneas de pedido en `InventarioUce.Entidades` y construir sus validadores `FluentValidation` en `InventarioUce.LogicaNegocio`.

## Contexto

La etapa 400 dejó funcionando categorías y productos. Para construir los servicios y formularios de clientes y pedidos se necesitan primero sus DTOs de entrada/salida y sus reglas de validación.

## Cambios

1. Crear en `InventarioUce.Entidades/Dtos` los DTOs de clientes:
   - `ClienteDto`: `Id`, `Name`, `Document`, `Email`, `Phone`, `Address`, `IsActive`, `TienePedidos` (o `CantidadPedidos`).
   - `GuardarClienteDto`: `Id` (`0` al crear), `Name`, `Document`, `Email`, `Phone`, `Address`, `IsActive`.

2. Crear en `InventarioUce.Entidades/Dtos` los DTOs de pedidos:
   - `PedidoResumenDto`: `Id`, `CustomerId`, `CustomerName`, `CustomerDocument`, `UserId`, `UserName`, `OrderDate`, `Total`, `CantidadLineas`.
   - `LineaPedidoDto`: `Id`, `ProductId`, `ProductName`, `Quantity`, `UnitPrice`, `Subtotal`.
   - `PedidoDetalleDto`: `Id`, `CustomerId`, `CustomerName`, `UserId`, `UserName`, `OrderDate`, `Total`, `IReadOnlyList<LineaPedidoDto> Lineas`.
   - `GuardarLineaPedidoDto`: `ProductId`, `Quantity`.
   - `GuardarPedidoDto`: `Id` (`0` al crear), `CustomerId`, `OrderDate`, `List<GuardarLineaPedidoDto> Lineas`.
   - `FiltroPedidoDto`: `CustomerId` (`int?`), `FechaDesde` (`DateTime?`), `FechaHasta` (`DateTime?`).

3. Crear en `InventarioUce.LogicaNegocio/Validadores` los validadores `FluentValidation` con mensajes en español:
   - `GuardarClienteValidator : AbstractValidator<GuardarClienteDto>`:
     - `Name` obligatorio, máximo 150 caracteres.
     - `Document` obligatorio, máximo 20 caracteres.
     - `Email` opcional, máximo 150 caracteres y formato de correo válido cuando no esté vacío.
     - `Phone` opcional, máximo 20 caracteres.
     - `Address` opcional, máximo 250 caracteres.
   - `GuardarPedidoValidator : AbstractValidator<GuardarPedidoDto>`:
     - `CustomerId` mayor que `0`.
     - `OrderDate` distinto del valor por defecto (`default(DateTime)`).
     - `Lineas` obligatorio y con al menos un elemento.
     - Cada línea valida `ProductId > 0` y `Quantity > 0`.
     - No permitir líneas duplicadas con el mismo `ProductId` dentro del mismo pedido, mostrando un mensaje que indique consolidar la cantidad en una sola línea.

4. Registrar los nuevos validadores en `RegistroDependencias.AgregarInventario`.

## Verificación

```bash
dotnet-win build src/InventarioUce.sln -c Release
```

Confirmar que los DTOs no exponen entidades de EF Core ni rompen las reglas de dependencia entre proyectos.

## Criterios de aceptación

- [ ] Los DTOs de clientes y pedidos existen en `InventarioUce.Entidades.Dtos`.
- [ ] `GuardarClienteValidator` y `GuardarPedidoValidator` cubren todas las reglas de forma, obligatoriedad y líneas duplicadas.
- [ ] Los validadores están registrados en `RegistroDependencias`.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Add customer and order DTOs and validators`

Antes de confirmar, actualizar en `plan.md` el estado de la etapa 500 a `en progreso`. Ese cambio forma parte de este primer commit.
