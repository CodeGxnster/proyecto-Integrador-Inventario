# Etapa 100: Arquitectura y configuración

## Objetivo

Dejar una base sólida para construir el sistema de gestión de inventario. Al terminar la etapa, la solución debe compilar, abrir una ventana principal, cargar su configuración desde un archivo JSON, escribir registros en consola y en archivo, y comprobar que la base de datos existe y responde.

Esta etapa no implementa todavía categorías, productos, clientes, pedidos ni inicio de sesión. Solo prepara el terreno para que las etapas siguientes trabajen sobre una estructura clara.

## Alcance

- Crear la solución y los cinco proyectos con sus referencias.
- Configurar el arranque de la aplicación y la inyección de dependencias.
- Centralizar la configuración en `appsettings.json`.
- Configurar Serilog para consola y archivo diario.
- Crear la ventana principal vacía con su menú básico.
- Crear el script que crea la base de datos vacía.
- Comprobar la conexión a SQL Server al iniciar y mostrar un mensaje claro si falla.
- Documentar cómo compilar, ejecutar y preparar la base de datos.

## Fuera de alcance

- Entidades, tablas, migraciones y repositorios. Corresponden a la etapa 200.
- Inicio de sesión y roles. Corresponden a la etapa 300.
- Formularios de categorías, productos, clientes o pedidos.
- Datos de prueba.
- Reportes y panel de resumen.
- Pruebas automatizadas.

## Sub-especificaciones

1. `101_solution_and_project_structure.md`: crea la solución, los cinco proyectos, las referencias y los archivos base del repositorio.
2. `102_configuration_and_logging.md`: agrega `appsettings.json`, las opciones de aplicación y el registro con Serilog.
3. `103_main_shell_and_dependency_injection.md`: reemplaza el formulario por defecto por la ventana principal y arma el contenedor de dependencias.
4. `104_database_bootstrap_and_connection_check.md`: agrega el script de base de datos, la comprobación de conexión y el mensaje de error correspondiente.
5. `105_stage_closure_and_handoff.md`: ejecuta las verificaciones finales, actualiza el estado del plan, escribe el README y prepara el traspaso.

Cada sub-especificación termina con un commit. El mensaje del commit describe el cambio y no menciona la metodología.

## Criterios de finalización

La etapa se considera terminada cuando se cumplen todos estos puntos:

- [ ] `dotnet-win build src/InventarioUce.sln -c Release` compila sin errores.
- [ ] La aplicación abre una ventana principal con el nombre y la versión tomados de `appsettings.json`.
- [ ] La aplicación escribe registros en la consola y en un archivo dentro de `logs`.
- [ ] `database/crear_base.sql` crea `InventarioUceDb` si no existe y se puede ejecutar más de una vez sin errores.
- [ ] La aplicación comprueba la conexión al iniciar. Si la base de datos no responde, muestra un mensaje claro y no se cierra de forma abrupta.
- [ ] `InventarioUce.Presentacion` no referencia `InventarioUce.AccesoDatos`.
- [ ] El README permite que otra persona compile, ejecute y prepare la base de datos sin ayuda adicional.
- [ ] El estado de la etapa en `plan.md` cambia a terminada.

## Decisiones de la etapa

- La solución se llama `InventarioUce` y vive en `src/InventarioUce.sln`.
- Los proyectos usan el prefijo `InventarioUce.` y el framework `net10.0` o `net10.0-windows`.
- La base de datos se llama `InventarioUceDb` y usa autenticación de Windows. No se guardan contraseñas en el repositorio.
- La cadena de conexión vive en `appsettings.json`. Es un archivo de configuración, no un secreto, porque usa autenticación integrada.
- Las dependencias de infraestructura se registran desde `LogicaNegocio` para que `Presentacion` no tenga que referenciar `AccesoDatos`.
- La comprobación de conexión de esta etapa usa `Microsoft.Data.SqlClient` directamente. La etapa 200 agregará EF Core sin eliminar este diagnóstico de arranque.

## Notas para el agente

- Leer `plan.md` y `deuda_tecnica.md` antes de empezar.
- Trabajar en la rama `architecture-and-configuration`, creada desde `main`.
- Marcar la etapa como en progreso en `plan.md` dentro del primer commit.
- No adelantar trabajo de etapas posteriores.
- Al terminar, escribir el prompt de traspaso para el agente de la etapa 200.
