# 302: Servicio de autenticación, permisos y sembrado de usuarios

## Objetivo

Implementar la validación de credenciales con FluentValidation, el servicio de autenticación, el verificador de permisos por rol para la capa de negocio y el sembrado idempotente de los usuarios `admin` y `vendedor`.

## Contexto

La infraestructura de hash y sesión ya existe. Falta el servicio que consulte la tabla `Users`, valide reglas de negocio y bloquee acciones restringidas en la capa de lógica, además de poblar los dos usuarios iniciales.

## Paquetes

Agregar a `InventarioUce.LogicaNegocio` el paquete estable compatible con `net10.0`:

- `FluentValidation`

## Cambios

1. Crear en `InventarioUce.Entidades` la carpeta `Dtos` (si aún no existe) con `SolicitudLoginDto`:
   - `Username` (`string`, inicializado en `string.Empty`).
   - `Password` (`string`, inicializado en `string.Empty`).

2. Crear en `InventarioUce.LogicaNegocio` la carpeta `Validadores` con `SolicitudLoginValidator : AbstractValidator<SolicitudLoginDto>`:
   - `Username` obligatorio, máximo 50 caracteres, con mensaje en español.
   - `Password` obligatorio, con mensaje en español.

3. Crear en `InventarioUce.LogicaNegocio/Seguridad` el contrato `IValidadorPermisos` y su implementación `ValidadorPermisos`:
   - `void ExigirSesionActiva()`: verifica que `ISesionActual.EstaAutenticado` sea verdadero; si no, registra advertencia y lanza `ExcepcionAutorizacion`.
   - `void ExigirRol(params string[] rolesPermitidos)`: exige sesión activa y comprueba que el rol del usuario actual esté en la lista permitida; si no, registra el intento no autorizado en Serilog y lanza `ExcepcionAutorizacion` con un mensaje claro en español.
   - `void ExigirAdministrador()`: atajo que exige `RolesUsuario.Administrador`.

4. Crear en `InventarioUce.LogicaNegocio` la carpeta `Servicios` con `IServicioAutenticacion` y `ServicioAutenticacion`:
   - `Task<ResultadoOperacion<UsuarioSesion>> IniciarSesionAsync(SolicitudLoginDto solicitud, CancellationToken cancellationToken = default)`:
     - Valida el DTO con `SolicitudLoginValidator`.
     - Busca el usuario por `Username` (normalizando espacios y comparando sin distinguir mayúsculas/minúsculas).
     - Si el usuario existe pero `IsActive` es `false`, registra el intento en el log y devuelve un resultado fallido indicando que la cuenta está inactiva.
     - Si el usuario no existe o la contraseña no coincide con `IHashContrasena.Verificar`, registra el intento fallido y devuelve un mensaje claro de credenciales incorrectas.
     - Si todo es válido, construye `UsuarioSesion`, llama a `ISesionActual.IniciarSesion(...)`, registra el inicio exitoso y devuelve el resultado correcto con los datos de sesión.
   - `void CerrarSesion()`: registra el cierre de sesión del usuario actual y llama a `ISesionActual.CerrarSesion()`.

5. Crear en `InventarioUce.LogicaNegocio/Seguridad` la clase `SembradorUsuarios : IInicializadorDatos`:
   - Recibe `IUnidadDeTrabajo` e `IHashContrasena` por constructor.
   - Si no existe un usuario con `Username == "admin"`, crea `admin` con nombre `"Administrador del Sistema"`, rol `RolesUsuario.Administrador`, `IsActive = true`, `CreatedAt = DateTime.UtcNow` y la contraseña `Admin123*` hasheada con `IHashContrasena`.
   - Si no existe un usuario con `Username == "vendedor"`, crea `vendedor` con nombre `"Vendedor de Tienda"`, rol `RolesUsuario.Vendedor`, `IsActive = true`, `CreatedAt = DateTime.UtcNow` y la contraseña `Vendedor123*` hasheada con `IHashContrasena`.
   - Guarda cambios solo si creó al menos un usuario.

6. Actualizar `RegistroDependencias.AgregarInventario`:
   - Registrar `IValidator<SolicitudLoginDto>` (o el validador directamente), `IValidadorPermisos`, `IServicioAutenticacion` y `SembradorUsuarios` como `IInicializadorDatos` (en alcance `Scoped`).
   - En `Program.cs`, resolver `IEnumerable<IInicializadorDatos>` dentro del scope inicial para que se ejecuten tanto el sembrado de catálogo/clientes de la etapa 200 como el sembrado de usuarios.

## Verificación

Compilar y ejecutar la aplicación una vez para disparar el sembrado, luego consultar la tabla `Users`:

```bash
dotnet-win build src/InventarioUce.sln -c Release
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
sqlexpress query -d InventarioUceDb "SELECT Id, Username, FullName, Role, IsActive, LEFT(PasswordHash, 25) AS HashInicio FROM Users"
```

Confirmar que existen exactamente las filas `admin` y `vendedor` con hash PBKDF2 y que al ejecutar la aplicación de nuevo no se duplican.

## Criterios de aceptación

- [ ] `FluentValidation` está instalado en `InventarioUce.LogicaNegocio`.
- [ ] `ServicioAutenticacion` valida entradas, verifica el hash PBKDF2, bloquea usuarios inactivos y actualiza `ISesionActual`.
- [ ] `IValidadorPermisos` lanza `ExcepcionAutorizacion` cuando falta sesión o el rol no tiene permiso.
- [ ] `SembradorUsuarios` crea `admin` y `vendedor` de forma idempotente usando `IHashContrasena`.
- [ ] La tabla `Users` contiene ambos usuarios con contraseñas hasheadas.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Add authentication service, role guard, and user seeding`
