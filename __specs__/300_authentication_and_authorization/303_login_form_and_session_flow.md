# 303: Formulario de acceso y flujo de sesión

## Objetivo

Crear el formulario de inicio de sesión `FrmLogin`, modificar el arranque de la aplicación para exigir autenticación antes de abrir `FrmPrincipal`, permitir cerrar sesión para cambiar de usuario y reflejar el usuario y rol en la ventana principal.

## Contexto

La autenticación y el sembrado de `admin` y `vendedor` ya funcionan en la capa de negocio, pero `Program.cs` todavía abre `FrmPrincipal` directamente sin pedir usuario ni contraseña.

## Cambios

1. Crear en `InventarioUce.Presentacion/Formularios` el formulario `FrmLogin` (y su diseñador):
   - Ventana de diálogo centrada en pantalla, sin botón de maximizar, título claro (por ejemplo `Iniciar sesión - Inventario UCE`).
   - Campos de usuario y contraseña (con `UseSystemPasswordChar = true` y opción opcional para mostrar u ocultar la contraseña).
   - Botones `Ingresar` (`AcceptButton`) y `Salir` (`CancelButton`).
   - Etiqueta de estado o mensaje de error claro dentro del formulario (o `MessageBox`) cuando falten datos, las credenciales sean inválidas o el usuario esté inactivo.
   - Recibe `IServicioAutenticacion` por constructor y nunca llama a `AccesoDatos`.
   - Limpia el campo de contraseña cuando el intento falla y devuelve `DialogResult.OK` solo cuando el inicio de sesión es exitoso.

2. Actualizar `FrmPrincipal`:
   - Recibir `ISesionActual` e `IServicioAutenticacion` por constructor (junto con `IOptions<OpcionesAplicacion>` e `IComprobadorConexion`).
   - Mostrar en la barra de estado el nombre completo y el rol del usuario autenticado (por ejemplo `Usuario: Administrador del Sistema (Administrador)`).
   - Agregar en el menú `Archivo` la opción `Cerrar sesión` antes de `Salir`.
   - Agregar una propiedad pública `bool CierreSesionSolicitado { get; private set; }` que se active cuando el usuario confirme cerrar sesión, cerrando `FrmPrincipal` sin pedir doble confirmación de salida de la aplicación.
   - Dejar visible en la zona informativa o menú la diferencia de rol actual, preparando el terreno para los módulos de las etapas 400 y 500.

3. Actualizar `Program.cs`:
   - Registrar `FrmLogin` como transitorio en el contenedor de servicios.
   - Reemplazar la llamada directa a `Application.Run(FrmPrincipal)` por un ciclo controlado:
     - Crear un scope o resolver `FrmLogin` y mostrarlo con `ShowDialog()`.
     - Si el resultado no es `DialogResult.OK` o `!sesionActual.EstaAutenticado`, salir del ciclo y finalizar la aplicación.
     - Si el acceso fue exitoso, resolver `FrmPrincipal` dentro de un scope propio (o nuevo scope por sesión) y ejecutar `Application.Run(frmPrincipal)`.
     - Si al cerrarse `FrmPrincipal`, `CierreSesionSolicitado` es `true`, llamar a `CerrarSesion` (si no se llamó ya en el formulario), limpiar y repetir el ciclo para mostrar `FrmLogin` nuevamente.
     - En caso contrario, salir del ciclo y cerrar la aplicación.

## Verificación

Compilar y probar los flujos manualmente:

```bash
dotnet-win build src/InventarioUce.sln -c Release
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

Comprobar:

- Al iniciar aparece `FrmLogin` antes de `FrmPrincipal`.
- Si se cierra o cancela `FrmLogin`, la aplicación termina sin abrir `FrmPrincipal`.
- Con credenciales inválidas muestra error claro y permanece en `FrmLogin`.
- Con `admin` / `Admin123*` entra a `FrmPrincipal` y muestra el nombre y rol `Administrador`.
- Al usar `Archivo > Cerrar sesión`, vuelve a `FrmLogin`.
- Con `vendedor` / `Vendedor123*` entra a `FrmPrincipal` y muestra el nombre y rol `Vendedor`.

## Criterios de aceptación

- [ ] `FrmLogin` existe y exige credenciales antes de abrir `FrmPrincipal`.
- [ ] El bucle de sesión permite cerrar sesión y volver a iniciar con otro usuario sin errores ni instancias abiertas.
- [ ] `FrmPrincipal` muestra el nombre completo y rol del usuario autenticado en la barra de estado.
- [ ] Los mensajes de error por credenciales incorrectas o campos vacíos son claros y en español.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Add login form and session lifecycle flow`
