# AD02 - CRUD de mantenimientos de vehículos

Aplicación ASP.NET Core MVC (.NET 10) de **Solanda Car Service** para registrar, listar, editar, eliminar y cambiar el estado de los mantenimientos de vehículos. Usa arquitectura de tres capas y SQL Server con ADO.NET (`Microsoft.Data.SqlClient`).

## Estructura

| Capa | Carpeta | Contenido |
|------|---------|-----------|
| Presentación | `Controllers/`, `Views/`, `wwwroot/` | `MantenimientosController`; vistas `Form` (solicitud), `Index` (administración) y `MisMantenimientos`; `site.js` (confirmación y buscador) |
| Negocio | `Services/` | `MantenimientoService`: validaciones del servidor (datos del cliente, claves foráneas, kilometraje, fecha, horario 08:00–17:00, atención y estado) |
| Datos | `Data/` | `MantenimientoRepository` (CRUD) y `CatalogoRepository` (combobox), con consultas parametrizadas |
| Modelos | `Models/` | `Mantenimiento`, `Vehiculo`, `TipoMantenimiento` |

El diseño y las páginas del [AD01](https://github.com/adrian-alexander-dev/WEB-3BM-B1-AD01-FundamentosDesarrolloWeb-AdrianPuedma) se conservan: Inicio, Servicios, Solicitar Servicio, Mis Mantenimientos, Administración e Iniciar Sesión, junto con `style.css`, las imágenes y SweetAlert2. Las solicitudes, que en el AD01 iban a `localStorage`, ahora se guardan en SQL Server. Cambios respecto al AD01:

- En el formulario, la placa se elige de un combobox cargado desde la BD (lo exige el AD02). La marca, el modelo y el año se muestran automáticamente.
- La edición se hace en una página con el formulario de solicitud, en lugar del popup del AD01.
- El panel de administración muestra también el kilometraje y las observaciones (lo exige el AD02).
- El estado se cambia con radio buttons al editar un mantenimiento (opción que permite el AD02 sin crear un catálogo adicional), y el panel lo muestra con los colores del AD01. Toda solicitud nueva empieza como Pendiente.

El login del AD01 se conserva como parte de la interfaz anterior (no lo exige el AD02). Funciona en el navegador, con los usuarios definidos en `wwwroot/js/javascript.js`, y no es seguridad real. El panel de Administración solo se muestra al administrador, y Mis Mantenimientos lista las solicitudes registradas con el correo del cliente:

| Usuario | Contraseña | Rol |
|---------|------------|-----|
| admin@mecanica.com | admin123 | Administrador |
| maria@gmail.com | maria123 | Cliente |

Script de base de datos: [`Database/AD02_Mantenimiento.sql`](Database/AD02_Mantenimiento.sql). Crea la BD `TallerAutomotrizAD02`, las tres tablas `Vehiculos`, `TiposMantenimiento` y `Mantenimientos` con sus relaciones, y los datos iniciales: 5 vehículos, 5 tipos de mantenimiento (los 4 servicios del AD01 más Alineación y Balanceo) y 2 mantenimientos de ejemplo.

## Requisitos

- .NET SDK 10
- SQL Server o SQL Server Express
- Visual Studio 2022+ o la CLI `dotnet`

## Instalación y ejecución

1. Ejecuta el script SQL en SSMS, o desde la terminal:
   ```powershell
   sqlcmd -S localhost -E -C -f 65001 -i Database/AD02_Mantenimiento.sql
   ```
   Para SQL Server Express usa `-S .\SQLEXPRESS`. **Atención:** el script borra y vuelve a crear las tablas, así que ejecutarlo de nuevo elimina los mantenimientos registrados.
2. Revisa la cadena de conexión `TallerDb` en `TallerAutomotrizAD02/appsettings.json`. Usa autenticación de Windows, así que no lleva credenciales. Si usas SQL Server Express, cambia `Server=localhost` por `Server=.\\SQLEXPRESS`.
3. Ejecuta la aplicación:
   ```powershell
   dotnet run --project TallerAutomotrizAD02
   ```
   Luego abre http://localhost:5028. También puedes abrir `TallerAutomotriz.slnx` en Visual Studio y presionar F5.

## Casos de prueba

| N.º | Prueba | Resultado |
|-----|--------|-----------|
| 1 | Insertar un tipo o vehículo por SQL y recargar el formulario | Aparece en el combobox correspondiente |
| 2 | Registrar un mantenimiento válido | Se guarda y aparece en el panel de Administración |
| 3 | Enviar un vehículo o tipo inexistente, kilometraje negativo, fecha pasada, hora fuera del horario o campos vacíos | No guarda y muestra los errores por campo |
| 4 | Editar un mantenimiento | Carga los combos con los valores actuales y guarda los cambios |
| 5 | Eliminar y confirmar | El registro desaparece del listado y de la BD |
| 6 | Reiniciar la aplicación | Los registros siguen disponibles |

## Uso de IA

<!-- Completa esta sección con tus propios prompts, ajustes y verificaciones. -->
- Herramienta: Claude Code (Anthropic).
- Uso: generación inicial del script SQL, los repositorios ADO.NET, el servicio, el controlador y las vistas.
- Verificación: compilación y ejecución de los 6 casos de prueba contra SQL Server local.
