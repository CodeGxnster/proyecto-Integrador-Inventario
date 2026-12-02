# 105: Cierre de la etapa y traspaso

## Objetivo

Verificar que la etapa 100 está completa, dejar la documentación mínima para otra persona y preparar el traspaso a la etapa 200.

## Contexto

Las cuatro sub-especificaciones anteriores ya están implementadas y confirmadas. Falta la verificación final, el README y el cambio de estado en el plan.

## Cambios

1. Crear el archivo `README.md` en la raíz con estas secciones:

- Nombre y descripción breve del proyecto.
- Tecnologías usadas.
- Requisitos previos: .NET 10, SQL Server Express y los comandos del entorno de trabajo.
- Estructura del repositorio descrita con una lista de rutas, sin diagramas.
- Preparación de la base de datos con el comando para ejecutar `database/crear_base.sql`.
- Compilación y ejecución con los comandos de `dotnet-win`.
- Configuración: ubicación de `appsettings.json`, cadena de conexión y opciones de la aplicación.
- Registro de eventos: ubicación de los archivos en `logs`.
- Reglas de dependencia entre proyectos.
- Estado del proyecto: etapa 100 terminada y etapas siguientes pendientes.

2. Ejecutar la verificación completa:

```bash
dotnet-win build src/InventarioUce.sln -c Release
sqlexpress run -d master database/crear_base.sql
sqlexpress query -d master "SELECT name FROM sys.databases WHERE name = 'InventarioUceDb'"
dotnet-win run --project src/InventarioUce.Presentacion/InventarioUce.Presentacion.csproj
```

3. Revisar que `InventarioUce.Presentacion.csproj` no tenga una referencia directa a `InventarioUce.AccesoDatos`.

4. Revisar que no queden archivos `Form1`, código de prueba ni cadenas de conexión escritas directamente en el código.

5. Revisar el archivo de log y confirmar que contiene el inicio, la comprobación de base de datos y el cierre.

6. Actualizar en `plan.md` el estado de la etapa 100 a `terminada`.

7. Revisar `deuda_tecnica.md`. Si durante la etapa apareció algo fuera de alcance, debe estar anotado. No borrar entradas existentes.

## Verificación

- La compilación Release termina sin errores ni advertencias nuevas.
- La aplicación abre y cierra de forma ordenada.
- La base de datos se puede crear desde cero con el script.
- El README sigue los pasos sin suponer conocimiento previo del proyecto.
- `git status` queda limpio después del commit.
- El historial de la rama tiene un commit por cada sub-especificación.

## Criterios de aceptación

- [ ] El README existe y está completo.
- [ ] Todas las casillas de los criterios de finalización de `spec.md` están cumplidas.
- [ ] La etapa figura como terminada en `plan.md`.
- [ ] La rama `architecture-and-configuration` tiene cinco commits de trabajo, uno por sub-especificación.
- [ ] No se hizo merge a `main`.
- [ ] El prompt de traspaso para la etapa 200 está escrito en la respuesta final.

## Commit

Mensaje sugerido: `Document project setup and verify base build`

El commit debe incluir el cambio de estado de la etapa en `plan.md` y el README.

## Prompt de traspaso

Al terminar la verificación, escribir en la respuesta final un prompt de traspaso para el agente que continuará con la etapa 200. Debe incluir:

- Descripción breve del proyecto y estado actual.
- Etapa a ejecutar y ruta de su `spec.md`.
- Rama a crear y rama base.
- Archivos que debe leer primero.
- Decisiones de la etapa 100 que debe respetar.
- Regla de un commit por sub-especificación y formato de los mensajes.
- Regla de no hacer merge a `main`.
- Aviso de que las especificaciones de la etapa 200 todavía no existen y que el primer trabajo es escribirlas para revisión del usuario.
- Indicación de terminar con su propio prompt de traspaso.
