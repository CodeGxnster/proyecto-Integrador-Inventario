# 101: Crear la solución y la estructura de capas

## Objetivo

Crear la solución `InventarioUce` con los cinco proyectos, sus referencias y los archivos base del repositorio. Al terminar, la solución debe compilar aunque todavía no tenga lógica de negocio.

## Contexto

El repositorio solo contiene `AGENTS.md` y la carpeta `__specs__`. No hay código ni solución. Esta sub-especificación crea el esqueleto sobre el que trabajarán las demás.

## Cambios

1. Crear en la raíz el archivo `global.json` para fijar el SDK:

```json
{
  "sdk": {
    "version": "10.0.300",
    "rollForward": "latestFeature"
  }
}
```

2. Crear en la raíz el archivo `.gitignore` con estas exclusiones como mínimo:

- `bin/`
- `obj/`
- `.vs/`
- `*.user`
- `*.suo`
- `logs/`
- `publish/`
- `TestResults/`
- `.idea/`
- `*.DotSettings.user`

3. Crear la solución y los proyectos:

```bash
dotnet-win new sln -n InventarioUce -o src
dotnet-win new classlib -n InventarioUce.Comun -o src/InventarioUce.Comun -f net10.0
dotnet-win new classlib -n InventarioUce.Entidades -o src/InventarioUce.Entidades -f net10.0
dotnet-win new classlib -n InventarioUce.AccesoDatos -o src/InventarioUce.AccesoDatos -f net10.0
dotnet-win new classlib -n InventarioUce.LogicaNegocio -o src/InventarioUce.LogicaNegocio -f net10.0
dotnet-win new winforms -n InventarioUce.Presentacion -o src/InventarioUce.Presentacion -f net10.0
```

4. Agregar los proyectos a la solución:

```bash
dotnet-win sln src/InventarioUce.sln add src/InventarioUce.Comun/InventarioUce.Comun.csproj
dotnet-win sln src/InventarioUce.sln add src/InventarioUce.Entidades/InventarioUce.Entidades.csproj
dotnet-win sln src/InventarioUce.sln add src/InventarioUce.AccesoDatos/InventarioUce.AccesoDatos.csproj
dotnet-win sln src/InventarioUce.sln add src/InventarioUce.LogicaNegocio/InventarioUce.LogicaNegocio.csproj
dotnet-win sln src/InventarioUce.sln add src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

5. Agregar las referencias entre proyectos:

```bash
dotnet-win add src/InventarioUce.AccesoDatos/InventarioUce.AccesoDatos.csproj reference src/InventarioUce.Comun/InventarioUce.Comun.csproj
dotnet-win add src/InventarioUce.AccesoDatos/InventarioUce.AccesoDatos.csproj reference src/InventarioUce.Entidades/InventarioUce.Entidades.csproj

dotnet-win add src/InventarioUce.LogicaNegocio/InventarioUce.LogicaNegocio.csproj reference src/InventarioUce.Comun/InventarioUce.Comun.csproj
dotnet-win add src/InventarioUce.LogicaNegocio/InventarioUce.LogicaNegocio.csproj reference src/InventarioUce.Entidades/InventarioUce.Entidades.csproj
dotnet-win add src/InventarioUce.LogicaNegocio/InventarioUce.LogicaNegocio.csproj reference src/InventarioUce.AccesoDatos/InventarioUce.AccesoDatos.csproj

dotnet-win add src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj reference src/InventarioUce.Comun/InventarioUce.Comun.csproj
dotnet-win add src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj reference src/InventarioUce.Entidades/InventarioUce.Entidades.csproj
dotnet-win add src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj reference src/InventarioUce.LogicaNegocio/InventarioUce.LogicaNegocio.csproj
```

6. Ajustar los archivos de proyecto:

- Mantener `Nullable` e `ImplicitUsings` habilitados en los cinco proyectos.
- En `InventarioUce.Presentacion`, confirmar `OutputType` igual a `WinExe`, `UseWindowsForms` igual a `true` y `TargetFramework` igual a `net10.0-windows`.
- Eliminar los archivos `Class1.cs` de las cuatro bibliotecas de clases.
- No eliminar todavía `Form1` ni el `Program.cs` generado por la plantilla. La sub-especificación 103 los reemplaza.

7. Compilar y corregir cualquier error de restauración o de referencias.

## Verificación

Ejecutar desde la raíz del repositorio:

```bash
dotnet-win build src/InventarioUce.sln -c Release
```

Comprobar que `InventarioUce.Presentacion.csproj` no contiene ninguna referencia a `InventarioUce.AccesoDatos`.

Comprobar que los cinco proyectos aparecen en la solución:

```bash
dotnet-win sln src/InventarioUce.sln list
```

## Criterios de aceptación

- [ ] Existe `src/InventarioUce.sln`.
- [ ] Existen los cinco proyectos con los nombres indicados.
- [ ] Las referencias cumplen las reglas de dependencia del plan.
- [ ] `Presentacion` no referencia `AccesoDatos`.
- [ ] `global.json` fija el SDK 10.0.300.
- [ ] `.gitignore` evita versionar binarios, objetos y logs.
- [ ] La compilación Release termina sin errores.

## Commit

Mensaje sugerido: `Create solution and layered project structure`

Antes de confirmar, actualizar en `plan.md` el estado de la etapa 100 a `en progreso`. Ese cambio forma parte de este primer commit.
