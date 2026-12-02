# Etapa 200: Modelo de datos y persistencia

## Objetivo

Modelar las entidades del sistema con Entity Framework Core, crear las tablas en SQL Server mediante migraciones y dejar listos el repositorio genérico, la unidad de trabajo y los datos iniciales de prueba. Al terminar esta etapa, la base de datos tendrá su estructura completa y la aplicación podrá leer y guardar información sin exponer `AccesoDatos` desde `Presentacion`.

Esta etapa construye los cimientos de datos sobre los que trabajarán las etapas siguientes. Todavía no incluye pantallas de inicio de sesión ni formularios de mantenimiento.

## Alcance

- Crear las seis entidades del dominio en `InventarioUce.Entidades`: `Category`, `Product`, `Customer`, `Order`, `OrderDetail` y `User`.
- Definir los contratos de repositorio genérico y unidad de trabajo, con soporte explícito para transacciones.
- Configurar `InventarioDbContext` y el mapeo con Fluent API en `InventarioUce.AccesoDatos`.
- Agregar una fábrica en tiempo de diseño para ejecutar migraciones desde la terminal con `dotnet-win ef`.
- Generar y aplicar la migración inicial sobre `InventarioUceDb`.
- Implementar el repositorio genérico, la unidad de trabajo y su registro en `RegistroDependencias`.
- Crear un sembrador inicial e idempotente de categorías, productos y clientes de prueba.
- Verificar las tablas y registros usando `sqlexpress`.

## Fuera de alcance

- Hash de contraseñas, usuarios de prueba `admin` y `vendedor`, formulario de acceso y permisos por rol. Corresponden a la etapa 300.
- Servicios y formularios de categorías y productos. Corresponden a la etapa 400.
- Servicios y formularios de clientes y pedidos. Corresponden a la etapa 500.
- Panel de resumen e integración final. Corresponden a la etapa 600.
- Pruebas automatizadas.

## Sub-especificaciones

1. `201_domain_entities_and_shared_contracts.md`: crea las entidades del dominio, las constantes de roles y los contratos de repositorio, unidad de trabajo e inicializador de datos.
2. `202_ef_core_context_and_configurations.md`: instala EF Core 10, crea `InventarioDbContext`, define las configuraciones de cada tabla y agrega la fábrica en tiempo de diseño.
3. `203_initial_migration_and_repositories.md`: genera y aplica la migración inicial, implementa el repositorio genérico y la unidad de trabajo y los registra en el contenedor de dependencias.
4. `204_initial_seed_data_and_verification.md`: crea el sembrador inicial de categorías, productos y clientes, lo ejecuta al iniciar y verifica los datos con `sqlexpress`.
5. `205_stage_closure_and_handoff.md`: ejecuta las verificaciones finales de la etapa, actualiza el estado en `plan.md` y prepara el prompt de traspaso a la etapa 300.

Cada sub-especificación termina con un commit. El mensaje del commit describe el cambio y no menciona la metodología.

## Criterios de finalización

La etapa se considera terminada cuando se cumplen todos estos puntos:

- [ ] Existen las tablas `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails` y `Users` en `InventarioUceDb` con sus claves primarias, claves foráneas e índices únicos.
- [ ] La migración inicial se genera y se aplica sin errores con `dotnet-win ef database update`.
- [ ] El repositorio genérico y la unidad de trabajo funcionan con `InventarioDbContext`, incluido el manejo de transacciones.
- [ ] Existen datos iniciales de categorías, productos y clientes en la base de datos y no se duplican si la aplicación se abre varias veces.
- [ ] Las consultas con `sqlexpress` muestran las seis tablas y los registros esperados.
- [ ] `InventarioUce.Presentacion` sigue sin referenciar `InventarioUce.AccesoDatos`.
- [ ] `dotnet-win build src/InventarioUce.sln -c Release` compila sin errores.
- [ ] El estado de la etapa 200 en `plan.md` cambia a terminada.

## Decisiones de la etapa

- Las entidades viven en `InventarioUce.Entidades` como clases simples sin atributos pesados de base de datos, para que las reglas de mapeo queden concentradas en `InventarioUce.AccesoDatos`.
- Las configuraciones de EF Core usan `DeleteBehavior.Restrict` en las relaciones para proteger el historial y evitar borrados en cascada accidentales.
- Los contratos `IRepositorio<T>` e `IUnidadDeTrabajo` viven en `InventarioUce.AccesoDatos` porque `LogicaNegocio` ya referencia a `AccesoDatos` y `Presentacion` nunca accede a repositorios directamente.
- El sembrado inicial en esta etapa solo carga categorías, productos y clientes. Los usuarios `admin` y `vendedor` se siembran en la etapa 300 junto con el algoritmo PBKDF2.
- Se mantiene el comprobador de conexión de la etapa 100 al arrancar, y después de verificar que SQL Server responde se ejecuta la carga inicial idempotente de datos.

## Notas para el agente

- Leer `plan.md`, `deuda_tecnica.md` y las especificaciones de la etapa 100 antes de empezar.
- Trabajar en la rama `data-model-and-persistence`, creada desde `architecture-and-configuration` si aún no se integró a `main`, o desde `main` si ya está integrada.
- Marcar la etapa 200 como `en progreso` en `plan.md` dentro del primer commit.
- Usar `dotnet-win` para compilar, ejecutar y correr comandos de EF Core, y `sqlexpress` para revisar la base de datos. No usar Visual Studio ni SSMS.
- Al terminar, escribir el prompt de traspaso para el agente de la etapa 300.
