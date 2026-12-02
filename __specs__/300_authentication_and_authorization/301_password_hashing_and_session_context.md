# 301: Hash de contraseñas, contratos de resultado y contexto de sesión

## Objetivo

Crear las piezas base de seguridad y respuesta compartida para toda la aplicación: el algoritmo de hash con PBKDF2 y sal, el modelo de sesión actual, la excepción de autorización y la clase estándar `ResultadoOperacion` que usarán todos los servicios de negocio.

## Contexto

La etapa 200 dejó la entidad y la tabla `Users`, pero no hay mecanismo para generar o comprobar hashes de contraseñas, ni un objeto que mantenga al usuario conectado durante la ejecución.

## Cambios

1. Crear en `InventarioUce.Comun` la carpeta `Resultados` con `ResultadoOperacion` y `ResultadoOperacion<T>`:
   - Propiedades: `bool Exito`, `string Mensaje`, `IReadOnlyList<string> Advertencias` y `IReadOnlyList<string> Errores` (y `T? Datos` en la versión genérica).
   - Métodos de fábrica claros: `Correcto`, `Fallido`, con soporte opcional para listas de advertencias o errores.
   - Evitar que los servicios devuelvan tuplas improvisadas en las etapas siguientes.

2. En `InventarioUce.Comun/Seguridad`, crear:
   - `UsuarioSesion`: registro o clase inmutable con `Id` (`int`), `Username` (`string`), `FullName` (`string`) y `Role` (`string`).
   - `ISesionActual`: interfaz con:
     - `UsuarioSesion? Usuario { get; }`
     - `bool EstaAutenticado { get; }`
     - `bool EsAdministrador { get; }`
     - `void IniciarSesion(UsuarioSesion usuario)`
     - `void CerrarSesion()`
   - `ExcepcionAutorizacion`: clase que hereda de `UnauthorizedAccessException` con constructores claros para mensajes de permiso denegado.
   - `IHashContrasena`: interfaz con `string GenerarHash(string contrasena)` y `bool Verificar(string contrasena, string hashAlmacenado)`.

3. Crear en `InventarioUce.LogicaNegocio` la carpeta `Seguridad` con:
   - `HashContrasenaPbkdf2 : IHashContrasena`:
     - Usa `RandomNumberGenerator.GetBytes(16)` para la sal.
     - Usa `Rfc2898DeriveBytes.Pbkdf2` con `HashAlgorithmName.SHA256`, 100.000 iteraciones y clave derivada de 32 bytes.
     - Serializa en formato `"{iteraciones}.{salBase64}.{hashBase64}"`.
     - Al verificar, valida que la entrada no sea nula o mal formada, extrae iteraciones, sal y hash esperado, calcula el hash de la contraseña recibida y compara con `CryptographicOperations.FixedTimeEquals`.
   - `SesionActual : ISesionActual`: mantiene la referencia en memoria del `UsuarioSesion` actual y la limpia al llamar a `CerrarSesion()`.

4. Registrar en `RegistroDependencias.AgregarInventario`:
   - `IHashContrasena` con `HashContrasenaPbkdf2` como `Singleton`.
   - `ISesionActual` con `SesionActual` como `Singleton`.

## Verificación

Ejecutar desde la raíz del repositorio:

```bash
dotnet-win build src/InventarioUce.sln -c Release
```

Confirmar que `Comun` no referencia ningún proyecto y `Presentacion` no referencia `AccesoDatos`.

## Criterios de aceptación

- [ ] `ResultadoOperacion` y `ResultadoOperacion<T>` existen en `InventarioUce.Comun.Resultados`.
- [ ] `UsuarioSesion`, `ISesionActual`, `ExcepcionAutorizacion` e `IHashContrasena` existen en `InventarioUce.Comun.Seguridad`.
- [ ] `HashContrasenaPbkdf2` genera sales aleatorias distintas en cada llamada y verifica con comparación en tiempo constante.
- [ ] `SesionActual` e `IHashContrasena` quedan registrados en `RegistroDependencias`.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Add PBKDF2 password hashing and session context`

Antes de confirmar, actualizar en `plan.md` el estado de la etapa 300 a `en progreso`. Ese cambio forma parte de este primer commit.
