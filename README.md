# MasterGame

Sistema web de reservas de equipos y eventos gamer. Permite alquilar consolas, realidad virtual, karaoke y otros equipos por horas, para jugar en el local o con entrega a domicilio, y separar entradas para torneos y eventos.

Hecho con C#, ASP.NET Web Forms, ADO.NET, SQL Server, Bootstrap 5 y JavaScript.

![Inicio](docs/capturas/inicio.png)

## Funcionalidades

- Tres roles: cliente, trabajador y administrador, con permisos configurables por pagina para los trabajadores.
- Catalogo de equipos por categoria con busqueda.
- Reservas con varios equipos, validando la disponibilidad segun la fecha y el horario elegidos.
- Entrega en el local o a domicilio (con costo de delivery).
- Pagos por adelanto o total; la reserva se confirma al completar el pago.
- Boleta con IGV, lista para imprimir.
- Asignacion de reservas al personal y seguimiento de las que ya fueron atendidas.
- Eventos con control de cupos e inscripciones.
- Reportes de ingresos por fecha y equipos mas reservados.

## Capturas

**Registro de clientes**

![Registro](docs/capturas/registro.png)

**Panel del administrador**

![Panel del administrador](docs/capturas/panel-administrador.png)

**Gestion de reservas** (cambio de estado, asignacion de trabajador y cobros)

![Gestion de reservas](docs/capturas/gestion-reservas.png)

## Base de datos

Modelo relacional de 12 tablas en SQL Server: `Usuario`, `Permiso`, `UsuarioPermiso`, `Categoria`, `Equipo`, `Local`, `EstadoReserva`, `Reserva`, `DetalleReserva`, `Pago`, `Evento` e `InscripcionEvento`.

Las reglas de negocio estan en procedimientos almacenados con transacciones (`sp_CrearReserva`, `sp_RegistrarPago`, `sp_InscribirEvento`, `sp_CancelarReserva`, etc.), apoyados por funciones (`fn_ValidarDisponibilidad`, `fn_TotalPagado`, `fn_CuposDisponibles`) y vistas para los listados y reportes.

## Seguridad

- Contrasenas guardadas con hash SHA-256 y sal aleatoria por usuario.
- Todas las consultas son parametrizadas para evitar inyeccion SQL.
- Salida codificada en las paginas para evitar XSS.
- Control de acceso por rol y por permiso en cada pagina.
- ViewState ligado a la sesion, cookies HttpOnly y bloqueo temporal despues de varios intentos fallidos de inicio de sesion.

## Como ejecutarlo

Requisitos: Visual Studio con la carga de trabajo de ASP.NET (.NET Framework 4.8) y SQL Server.

1. Restaurar la base de datos `MasterGameDB` en SQL Server.
2. Abrir `MasterGame.sln` en Visual Studio.
3. Revisar la cadena de conexion en `MasterGame/Web.config` (por defecto usa la instancia local `.`; si usas SQL Express cambiala a `.\SQLEXPRESS`).
4. Ejecutar con F5.

En `Web.config` tambien se pueden cambiar el costo del delivery, la tasa de IGV y el RUC que aparece en la boleta.

## Estructura

```
MasterGame/
├── Datos/        acceso a datos, seguridad, sesion y pagina base
├── Cliente/      nueva reserva, mis reservas, mis entradas
├── Trabajador/   reservas asignadas
├── Gestion/      panel, reservas, equipos, eventos, reportes, usuarios
├── Content/      estilos
├── Scripts/      javascript
└── *.aspx        inicio, catalogo, eventos, login, registro, boleta
```
