# Etapa 600: Integración y entrega

## Objetivo

Unir todos los módulos del sistema bajo una navegación clara en `FrmPrincipal`, agregar un panel de resumen con indicadores en tiempo real, completar el `README.md` para usuarios y desarrolladores, generar la publicación Release en `publish` y ejecutar la verificación de punta a punta con ambos roles para cerrar el proyecto.

## Alcance

- Crear el DTO y servicio de resumen (`IServicioResumen` y `ServicioResumen`) para consultar indicadores de inventario y ventas del día.
- Rediseñar el centro de `FrmPrincipal` como panel de resumen con accesos directos y actualización automática al volver de cualquier módulo.
- Organizar los menús y botones de navegación de `FrmPrincipal` respetando los permisos de `Administrador` y `Vendedor`.
- Completar el `README.md` con instalación, preparación de base de datos, migraciones, configuración, uso por módulos, usuarios de prueba y estructura del repositorio.
- Generar y verificar la publicación Release en la carpeta `publish` usando `dotnet-win publish`.
- Revisar `deuda_tecnica.md` para asegurar que no queden pendientes críticos abiertos.
- Ejecutar una prueba de punta a punta con `admin` y `vendedor` y cerrar el plan.

## Fuera de alcance

- Nuevas entidades, tablas o módulos que no estén en `plan.md`.
- Exportación de reportes a Excel o PDF.
- Pruebas automatizadas.

## Sub-especificaciones

1. `601_dashboard_service_and_queries.md`: crea `ResumenPanelDto`, `IServicioResumen` y `ServicioResumen` con su registro en DI.
2. `602_main_shell_navigation_and_dashboard.md`: integra el panel de resumen y la navegación unificada por rol en `FrmPrincipal`.
3. `603_documentation_and_release_publish.md`: actualiza el `README.md` completo, revisa `deuda_tecnica.md` y genera y prueba la publicación en `publish`.
4. `604_end_to_end_verification_and_closure.md`: realiza la prueba completa de punta a punta con ambos roles, actualiza `plan.md` a terminada y cierra con el resumen final del proyecto.

Cada sub-especificación termina con un commit. El mensaje del commit describe el cambio y no menciona la metodología.

## Criterios de finalización

La etapa se considera terminada cuando se cumplen todos estos puntos:

- [ ] `FrmPrincipal` permite acceder de forma clara a categorías, productos, clientes, pedidos, cierre de sesión y estado de base de datos según el rol.
- [ ] El panel de resumen muestra cantidad total de productos, cantidad de productos con existencia baja, total de pedidos registrados y monto de ventas del día.
- [ ] El flujo completo se prueba de punta a punta tanto con `admin` como con `vendedor`.
- [ ] El `README.md` explica instalación, configuración, uso, usuarios de prueba (con aviso de cambiar claves en producción) y estructura del proyecto.
- [ ] La publicación Release en `publish` se genera con `dotnet-win publish` y abre correctamente la aplicación.
- [ ] No quedan entradas críticas abiertas en `deuda_tecnica.md`.
- [ ] `dotnet-win build src/InventarioUce.sln -c Release` compila sin errores.
- [ ] El estado de la etapa 600 en `plan.md` cambia a terminada.

## Decisiones de la etapa

- Las ventas del día se calculan sumando `Total` de los pedidos cuya fecha (`OrderDate`) corresponde al día calendario actual (`DateTime.Today` hasta el fin del día), usando el mismo criterio horario local que el usuario ve en `FrmPedidos`.
- `publish/` está excluido en `.gitignore`; se genera y verifica en el entorno local sin añadir binarios publicados al repositorio Git.
- Por ser la última etapa del plan, la sub-especificación de cierre termina con un resumen final del proyecto en lugar de un prompt de traspaso.

## Notas para el agente

- Leer `plan.md`, `deuda_tecnica.md` y las especificaciones de las etapas anteriores antes de empezar.
- Trabajar en la rama `integration-and-delivery`, creada desde `customers-and-orders` si aún no se integró a `main`, o desde `main` si ya está integrada.
- Marcar la etapa 600 como `en progreso` en `plan.md` dentro del primer commit.
- Usar `dotnet-win` y `sqlexpress` en todas las verificaciones.
- No hacer merge a `main` por cuenta propia; el usuario decide cuándo y cómo integrar la rama.
