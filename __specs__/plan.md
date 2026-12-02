# Plan del proyecto: sistema de gestión de inventario

## 1. Resumen

Aplicación de escritorio para administrar el inventario de un negocio pequeño. Permite gestionar categorías y productos, registrar clientes y pedidos con varias líneas, controlar las existencias y restringir el acceso según el rol del usuario.

El repositorio parte de cero. Solo existe `AGENTS.md` con las reglas del entorno. El proyecto se construye por etapas. Cada etapa deja una rama, una especificación y un conjunto de commits verificables.

## 2. Stack

- C# sobre .NET 10.
- Windows Forms con `net10.0-windows`.
- Entity Framework Core 10 sobre SQL Server Express.
- Inyección de dependencias con `Microsoft.Extensions.DependencyInjection`.
- Configuración con `appsettings.json` y `Microsoft.Extensions.Configuration`.
- Registro de eventos con Serilog, en consola y archivo.
- Validaciones con FluentValidation.
- Base de datos `InventarioUceDb` en `localhost\SQLEXPRESS` con autenticación de Windows.

## 3. Arquitectura

Cinco proyectos dentro de `src`:

- `InventarioUce.Comun`: contratos compartidos, opciones de configuración y utilidades sin dependencias de negocio.
- `InventarioUce.Entidades`: entidades del dominio y DTOs.
- `InventarioUce.AccesoDatos`: contexto de EF Core, configuraciones, repositorios y unidad de trabajo.
- `InventarioUce.LogicaNegocio`: servicios, validadores y reglas de negocio.
- `InventarioUce.Presentacion`: formularios Windows Forms y punto de arranque.

Reglas de dependencia:

- `Comun` no depende de ningún otro proyecto.
- `Entidades` no depende de ningún otro proyecto.
- `AccesoDatos` depende de `Comun` y `Entidades`.
- `LogicaNegocio` depende de `Comun`, `Entidades` y `AccesoDatos`.
- `Presentacion` depende de `Comun`, `Entidades` y `LogicaNegocio`. No referencia `AccesoDatos` de forma directa.

La presentación obtiene los servicios por inyección de dependencias. El registro de la infraestructura se expone desde `LogicaNegocio` para respetar la regla anterior.

## 4. Modelo de datos

### Category

- `Id`: entero, clave primaria, autoincremental.
- `Name`: texto obligatorio, máximo 100 caracteres, único.

### Product

- `Id`: entero, clave primaria, autoincremental.
- `Name`: texto obligatorio, máximo 150 caracteres.
- `Price`: decimal 18,2, mayor que cero.
- `Stock`: entero, mayor o igual que cero.
- `CategoryId`: entero, clave foránea obligatoria hacia `Category`.

### Customer

- `Id`: entero, clave primaria, autoincremental.
- `Name`: texto obligatorio, máximo 150 caracteres.
- `Document`: texto obligatorio, máximo 20 caracteres, único.
- `Email`: texto opcional, máximo 150 caracteres.
- `Phone`: texto opcional, máximo 20 caracteres.
- `Address`: texto opcional, máximo 250 caracteres.
- `IsActive`: booleano, verdadero por defecto.

### Order

- `Id`: entero, clave primaria, autoincremental.
- `CustomerId`: entero, clave foránea obligatoria hacia `Customer`.
- `UserId`: entero, clave foránea obligatoria hacia `User`.
- `OrderDate`: fecha y hora de registro.
- `Total`: decimal 18,2, calculado a partir de las líneas.

### OrderDetail

- `Id`: entero, clave primaria, autoincremental.
- `OrderId`: entero, clave foránea obligatoria hacia `Order`.
- `ProductId`: entero, clave foránea obligatoria hacia `Product`.
- `Quantity`: entero mayor que cero.
- `UnitPrice`: decimal 18,2 mayor que cero.

### User

- `Id`: entero, clave primaria, autoincremental.
- `Username`: texto obligatorio, máximo 50 caracteres, único.
- `FullName`: texto obligatorio, máximo 150 caracteres.
- `PasswordHash`: texto obligatorio con el hash y la sal.
- `Role`: texto obligatorio. Valores: `Administrador` o `Vendedor`.
- `IsActive`: booleano, verdadero por defecto.
- `CreatedAt`: fecha y hora de creación.

## 5. Reglas de negocio base

- El nombre de una categoría no se repite.
- No se puede eliminar una categoría que tenga productos asociados.
- El precio de un producto debe ser mayor que cero.
- La existencia de un producto no puede ser negativa.
- No se puede eliminar un producto que aparezca en algún pedido. Se conserva para no romper el historial.
- No se puede eliminar un cliente que tenga pedidos. En ese caso se desactiva y deja de aparecer para pedidos nuevos, pero su historial se conserva.
- Un pedido debe tener al menos una línea.
- La cantidad de cada línea debe ser mayor que cero y no puede superar la existencia disponible.
- Al guardar un pedido se descuentan las existencias en una sola transacción.
- Al editar un pedido se devuelven las cantidades anteriores, se validan las nuevas y se descuentan otra vez, todo en una transacción.
- Al eliminar un pedido se devuelven las existencias.
- Se muestra una advertencia cuando la existencia queda por debajo del umbral configurado. El umbral inicial es 5.

## 6. Autenticación y autorización

- La aplicación exige iniciar sesión antes de mostrar el formulario principal.
- Las contraseñas se guardan con PBKDF2, sal aleatoria y un número alto de iteraciones. Nunca se guarda la contraseña en texto plano.
- Roles:
  - `Administrador`: acceso completo a categorías, productos, clientes, pedidos y ajustes de existencia.
  - `Vendedor`: consulta el catálogo, gestiona clientes y registra pedidos. No crea, modifica ni elimina productos o categorías. No elimina pedidos.
- La autorización se aplica en la interfaz y en los servicios de negocio. Ocultar un botón no es suficiente.
- Se siembran dos usuarios de prueba: `admin` con contraseña `Admin123*` y `vendedor` con contraseña `Vendedor123*`. La documentación indica cambiarlas en un entorno real.

## 7. Requisitos y etapas

| Requisito | Descripción | Etapa |
| --- | --- | --- |
| RF-01 | Registrar productos | 400 |
| RF-02 | Consultar productos | 400 |
| RF-03 | Modificar productos | 400 |
| RF-04 | Eliminar productos | 400 |
| RF-05 | Buscar productos | 400 |
| RF-06 | Gestionar categorías | 400 |
| RF-07 | Validar los datos introducidos | 200, 300, 400 y 500 |
| RF-08 | Controlar las existencias | 400 y 500 |
| RF-09 | Persistir en una base de datos | 200 |
| RF-10 | Mostrar mensajes de error y confirmación | 100, 400 y 500 |
| Extra | Clientes y pedidos con maestro-detalle | 500 |
| Extra | Autenticación y autorización | 300 |

## 8. Etapas

### Etapa 100: Arquitectura y configuración

- Objetivo: dejar una solución compilable y ejecutable con las cinco capas, configuración centralizada, registro de eventos y conexión verificada con SQL Server.
- Terminada cuando:
  - La solución compila en modo Release.
  - La aplicación abre una ventana principal con el nombre y la versión leídos de `appsettings.json`.
  - Se crea un archivo de log diario en `logs`.
  - El script de base de datos crea `InventarioUceDb` si no existe y se puede ejecutar varias veces.
  - La aplicación muestra un mensaje claro cuando no puede conectarse a la base de datos y no se cierra de forma abrupta.
  - `Presentacion` no referencia `AccesoDatos`.
  - El README explica cómo compilar, ejecutar y preparar la base de datos.
- Depende de: nada.
- Rama: `architecture-and-configuration`.
- Estado: terminada.

### Etapa 200: Modelo de datos y persistencia

- Objetivo: modelar las entidades del inventario, los clientes, los pedidos y los usuarios con EF Core, crear la base de datos con migraciones y dejar repositorios y unidad de trabajo.
- Terminada cuando:
  - Existen las tablas `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails` y `Users` con sus claves y relaciones.
  - La migración inicial se aplica sin errores sobre `InventarioUceDb`.
  - El repositorio genérico y la unidad de trabajo funcionan con el contexto.
  - Hay datos iniciales de categorías, productos y clientes para probar la aplicación.
  - Las consultas de verificación con `sqlexpress` muestran los registros esperados.
- Depende de: 100.
- Rama: `data-model-and-persistence`.
- Estado: terminada.

### Etapa 300: Autenticación y autorización

- Objetivo: exigir inicio de sesión, guardar contraseñas de forma segura y aplicar permisos por rol en toda la aplicación.
- Terminada cuando:
  - El inicio de la aplicación muestra el formulario de acceso.
  - Un usuario válido entra al sistema y ve su nombre y rol.
  - Un usuario inactivo o con credenciales incorrectas recibe un mensaje claro y no entra.
  - Las contraseñas se guardan con PBKDF2 y sal.
  - El rol `Vendedor` no puede ejecutar acciones de administrador, incluso si intenta llamar al servicio directamente.
  - Existen los usuarios de prueba `admin` y `vendedor`.
  - El cierre de sesión vuelve al formulario de acceso.
- Depende de: 200.
- Rama: `authentication-and-authorization`.
- Estado: terminada.

### Etapa 400: Gestión de categorías y productos

- Objetivo: implementar el CRUD completo de categorías y productos, con validaciones, búsqueda, control de existencias y mensajes de error y confirmación.
- Terminada cuando:
  - Se pueden listar, registrar, consultar, modificar y eliminar categorías.
  - No se puede repetir el nombre de una categoría ni eliminar una categoría con productos.
  - Se pueden listar, registrar, consultar, modificar y eliminar productos.
  - No se puede eliminar un producto que aparezca en un pedido.
  - El precio y la existencia se validan antes de guardar.
  - La búsqueda de productos funciona por nombre y se puede combinar con la categoría.
  - Los productos con existencia baja se identifican visualmente.
  - Cada operación muestra confirmación o error según corresponda.
  - Los permisos de la etapa 300 se respetan en los formularios y en los servicios.
- Depende de: 300.
- Rama: `catalog-management`.
- Estado: en progreso.

### Etapa 500: Clientes y pedidos con detalle

- Objetivo: implementar el CRUD de clientes y el registro de pedidos con varias líneas, cálculo de totales, control de existencias y transacciones.
- Terminada cuando:
  - Se pueden listar, registrar, consultar, modificar y eliminar clientes.
  - Un cliente con pedidos no se elimina: se desactiva y conserva su historial.
  - Se puede crear un pedido con cliente, fecha y varias líneas de productos.
  - El total del pedido se calcula automáticamente y se guarda.
  - El pedido no se guarda si una línea supera la existencia disponible.
  - El guardado del pedido y el descuento de existencias ocurren en una sola transacción.
  - Si falla cualquier parte del guardado, no queda ningún cambio parcial.
  - Al editar o eliminar un pedido, las existencias se ajustan correctamente.
  - Se pueden buscar pedidos por cliente y rango de fechas.
  - Se muestran mensajes de error y confirmación en todas las operaciones.
- Depende de: 400.
- Rama: `customers-and-orders`.
- Estado: pendiente.

### Etapa 600: Integración y entrega

- Objetivo: unir todos los módulos en una navegación clara, agregar un panel de resumen, completar la documentación y dejar una compilación lista para entregar.
- Terminada cuando:
  - El formulario principal permite entrar a todos los módulos según el rol.
  - El panel de resumen muestra cantidad de productos, productos con existencia baja, pedidos registrados y ventas del día.
  - El flujo completo se prueba de punta a punta con ambos roles.
  - El README explica instalación, configuración, uso, usuarios de prueba y estructura del proyecto.
  - La compilación Release se publica en una carpeta `publish`.
  - No quedan entradas críticas abiertas en `deuda_tecnica.md`.
- Depende de: 500.
- Rama: `integration-and-delivery`.
- Estado: pendiente.

## 9. Reglas de trabajo

- Una rama por etapa. La rama se crea desde la etapa anterior si aún no se ha integrado; si ya se integró, se crea desde `main`.
- Un commit por sub-especificación. No se agrupan varias sub-especificaciones en un commit.
- El mensaje del commit describe el cambio en lenguaje normal. No menciona especificaciones, números, etapas, sub-especificaciones, agentes ni la metodología.
- No se escribe directamente en `main`.
- No se reescribe el historial de una rama compartida y no se usa `force push`.
- Si aparece un problema fuera del alcance de la sub-especificación actual, se anota en `deuda_tecnica.md` y se incluye esa anotación en el mismo commit. No se corrige en ese momento.
- Al terminar una etapa, el agente escribe el prompt de traspaso para el siguiente agente.

## 10. Fuera de alcance

- Proveedores, compras y facturación.
- Módulo de usuarios para crear o editar cuentas desde la interfaz.
- Reportes avanzados y exportación a Excel.
- Aplicación web o móvil.
- Sincronización con servicios externos.
- Pruebas automatizadas. La verificación de esta entrega es por compilación y pruebas manuales guiadas.
