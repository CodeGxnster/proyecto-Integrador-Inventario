# Etapa 300: Autenticación y autorización

## Objetivo

Exigir el inicio de sesión antes de entrar al sistema, guardar las contraseñas de forma segura con PBKDF2 y aplicar el control de permisos por rol tanto en los formularios como en los servicios de negocio. Al terminar esta etapa, solo los usuarios activos con credenciales válidas podrán ingresar, verán su nombre y rol en la ventana principal y el rol `Vendedor` tendrá bloqueadas las acciones exclusivas de `Administrador`.

## Alcance

- Implementar el hash y la verificación de contraseñas con PBKDF2, sal aleatoria y comparación en tiempo constante.
- Definir el contexto de sesión del usuario autenticado (`ISesionActual`) y los contratos estándar de resultado y error de autorización.
- Instalar `FluentValidation` en `InventarioUce.LogicaNegocio` para validar credenciales de acceso.
- Crear `IServicioAutenticacion` y `ServicioAutenticacion`, más un verificador reutilizable de permisos por rol para los servicios.
- Sembrar de forma idempotente los usuarios de prueba `admin` (`Admin123*`) y `vendedor` (`Vendedor123*`).
- Crear `FrmLogin`, exigir el acceso antes de mostrar `FrmPrincipal` y soportar el cierre de sesión para volver al formulario de acceso.
- Mostrar el usuario y el rol en la barra de estado de `FrmPrincipal`.

## Fuera de alcance

- Pantalla para crear, editar o desactivar usuarios desde la interfaz (fuera del alcance del proyecto según `plan.md`).
- Recuperación de contraseñas por correo o cambio de contraseña desde la interfaz.
- Formularios de categorías, productos, clientes y pedidos. Corresponden a las etapas 400 y 500.
- Panel de resumen e integración final. Corresponden a la etapa 600.
- Pruebas automatizadas.

## Sub-especificaciones

1. `301_password_hashing_and_session_context.md`: agrega `ResultadoOperacion`, `ExcepcionAutorizacion`, el hasheador PBKDF2 y el contexto de sesión actual.
2. `302_auth_service_and_user_seeding.md`: agrega `FluentValidation`, el servicio de autenticación, el verificador de permisos por rol y el sembrado de `admin` y `vendedor`.
3. `303_login_form_and_session_flow.md`: crea `FrmLogin`, ajusta el flujo de arranque y cierre de sesión en `Program.cs` y muestra la sesión actual en `FrmPrincipal`.
4. `304_stage_closure_and_handoff.md`: verifica el inicio de sesión, los hash en SQL Server, los permisos por rol y el cierre de sesión, actualiza `plan.md` y prepara el traspaso a la etapa 400.

Cada sub-especificación termina con un commit. El mensaje del commit describe el cambio y no menciona la metodología.

## Criterios de finalización

La etapa se considera terminada cuando se cumplen todos estos puntos:

- [ ] Al abrir la aplicación, se muestra `FrmLogin` antes de `FrmPrincipal`.
- [ ] Un usuario activo con credenciales correctas entra al sistema y ve su nombre completo y su rol en `FrmPrincipal`.
- [ ] Un usuario inactivo o con credenciales incorrectas recibe un mensaje claro en español y no entra.
- [ ] Las contraseñas almacenadas en `Users` usan PBKDF2 con sal aleatoria, nunca texto plano.
- [ ] El verificador de permisos impide que el rol `Vendedor` ejecute operaciones de `Administrador`, incluso si se llama al servicio directamente sin pasar por la interfaz.
- [ ] Existen los usuarios sembrados `admin` (rol `Administrador`) y `vendedor` (rol `Vendedor`).
- [ ] `Archivo > Cerrar sesión` limpia la sesión y vuelve a mostrar `FrmLogin`.
- [ ] `dotnet-win build src/InventarioUce.sln -c Release` compila sin errores.
- [ ] El estado de la etapa 300 en `plan.md` cambia a terminada.

## Decisiones de la etapa

- El algoritmo PBKDF2 usa SHA-256, sal aleatoria de 16 bytes, al menos 100.000 iteraciones y comparación en tiempo constante mediante `CryptographicOperations.FixedTimeEquals`.
- El contexto de sesión (`ISesionActual`) se registra como `Singleton` en la aplicación de escritorio, ya que representa la sesión única del usuario conectado en esa instancia de Windows Forms.
- Los servicios protegidos validan el rol mediante un componente de negocio (`IValidadorPermisos`) al inicio de cada operación restringida y lanzan `ExcepcionAutorizacion` si el usuario no tiene sesión o no cumple el rol requerido.
- El flujo de arranque usa un ciclo controlado en `Program.cs` para permitir cerrar sesión y volver a autenticar sin reiniciar el proceso ni dejar instancias colgadas.

## Notas para el agente

- Leer `plan.md`, `deuda_tecnica.md` y las especificaciones de las etapas 100 y 200 antes de empezar.
- Trabajar en la rama `authentication-and-authorization`, creada desde `data-model-and-persistence` si aún no se integró a `main`, o desde `main` si ya está integrada.
- Marcar la etapa 300 como `en progreso` en `plan.md` dentro del primer commit.
- Respetar la regla de que `InventarioUce.Presentacion` no referencia `InventarioUce.AccesoDatos`.
- Al terminar, escribir el prompt de traspaso para el agente de la etapa 400.
