# Informacion General Del proyecto FondoReservasXYZ
## Definicion de la arquitectura

Se definio la arquitectura por capas mediante desacoplamiento, se crearon 4 capas las cuales separan las utilidades del proyecto de forma sencilla y entendible, separando tanto los datos como las reglas de negocio en capas separadas, ademas cada capa solo puede usar la mas interna asi se evitan dependencias circulares y se hace mas facil trabajar.
```bash
FondoReservasXYZ
    ├── ReservasFondoXYZ.Web
    ├── ReservasFondoXYZ.Business
    ├── ReservasFondoXYZ.Data
    ├── ReservasFondoXYZ.Common
```
### Capa Data

En esta capa se definieron las entidades y las conexiones a la base de datos en los repositorios, se dividio en carpetas para hacer entendible cada modulo, ademas de definir las respuestas esperadas de los store procedures, se uso Database firts para mappear las entidades de forma automatica y luego se agrego identity para hacer la gestion de usuarios.

En esta capa solo se obtiene acceso a datos no hay nada de reglas de negocio solo conexiones a la base de datos, cuando se entra a la carpeta se ve de esta forma

```bash

│ Entities
│ ├── Alojamiento.cs
│ ├── ApplicationUser.cs
│ ├── Ocupacion.cs
│ ├── Reserva.cs
│ ├── ReservaDetalle.cs
│ ├── ReservasContext.cs
│ ├── Sede.cs
│ ├── Tarifa.cs
│ └── Temporada.cs
├── Exeptions
│ └── DomainExeption.cs
├── Repositories
│ ├── AlojamientoRepository.cs
│ ├── ReservaRepository.cs
│ ├── SedeRepository.cs
│ ├── TarifaRepository.cs
│ └── TemporadaRepository.cs
├── ReservasFondoXYZ.Data.csproj
└── StoredProcedures
├── CalcularTotalResult.cs
├── DisponibilidadResult.cs
├── TarifaResult.cs
└── VerificarDisponibilidadResult.cs
```

### Capa Common

En esta capa se definen funcionalidades transversales, como lo es el envio de correos y sus configuraciones, tambien puede en algun momento definir enlaces a API externas o servicios que se necesiten fuera de la applicacion.

  

### Capa Bussines

En esta capa se definieron los principales servicios y reglas de negocio, iniciando por validaciones sencillas, calculo de las tarifas mediante el uso de los repositorios, funcionalidades de las reservas y los DTOs que se encargan de enviar los datos a la capa exterior, aqui no se accede directamente a la Base de datos, se usan los repositorios de la capa Data inyectados para cumplir el principio de responsabilidad unica.

Al entrar te encontraras con lo siguiente:

``` bash

DTOs

│ ├── AlojamientoDto.cs
│ ├── CalculoTotalDto.cs
│ ├── DisponibilidadDto.cs
│ ├── ReservaDto.cs
│ ├── SedeDto.cs
│ ├── TarifaDto.cs
│ ├── TarifaSalidaDto.cs
│ └── TemporadaDto.cs
├── ReservasFondoXYZ.Business.csproj
└── Services
├── AlojamientoService.cs
├── ReservaService.cs
├── SedeService.cs
├── TarifaService.cs
└── TemporadaService.cs
```

### Capa de Presentación

En esta capa se orquestan los controladores las vistas, los controladores son encargados de enviar los datos a la vista trayendo los datos desde los servicios de la capa business, las vistas están definidas tipo MVC el la carpeta Views veras las divisiones de los servicios de forma sencilla, las vistas estan encargadas unicamente de mostrar los datos al usuario.
Al entrar te encontraras con lo siguiente
```bash
 ReservasFondoXYZ.Web
    ├── appsettings.Development.json -> configuraciones de desarrollo
    ├── appsettings.json -> configuraciones de produccion
    ├── Controllers
    │   ├── AccountController.cs
    │   ├── DashboardController.cs
    │   ├── HomeController.cs
    │   ├── ReservasController.cs
    │   └── SedeController.cs
    ├── Dockerfile
    ├── Models
    │   ├── AccountViewModels.cs
    │   ├── ErrorViewModel.cs
    │   ├── ForgotPasswordViewModel.cs
    │   ├── ReservarViewModel.cs
    │   └── ResetPasswordViewModel.cs
    ├── Program.cs
    ├── ReservasFondoXYZ.Web.csproj
    └── Views
        ├── Account
        │   ├── ForgotPasswordConfirmation.cshtml
        │   ├── ForgotPasswordConfirmation.cshtml.cs
        │   ├── ForgotPassword.cshtml
        │   ├── ForgotPassword.cshtml.cs
        │   ├── Login.cshtml
        │   ├── Login.cshtml.cs
        │   ├── Register.cshtml
        │   ├── Register.cshtml.cs
        │   ├── ResetPasswordConfirmation.cshtml
        │   ├── ResetPasswordConfirmation.cshtml.cs
        │   ├── ResetPassword.cshtml
        │   └── ResetPassword.cshtml.cs
        ├── Dashboard
        │   ├── Index.cshtml
        │   └── Index.cshtml.cs
        ├── Home
        │   ├── Index.cshtml
        │   └── Privacy.cshtml
        ├── Login.cshtml.cs
        ├── Reservas
        │   ├── Buscar.cshtml
        │   ├── Buscar.cshtml.cs
        │   ├── Crear.cshtml
        │   ├── Crear.cshtml.cs
        │   ├── Detalle.cshtml
        │   ├── Detalle.cshtml.cs
        │   ├── MisReservas.cshtml
        │   └── MisReservas.cshtml.cs
        ├── Sede
        │   ├── GetSedeId.cshtml
        │   └── GetSedeId.cshtml.cs
        ├── Shared
        │   ├── Error.cshtml
        │   ├── _Layout.cshtml
        │   ├── _Layout.cshtml.css
        │   └── _ValidationScriptsPartial.cshtml
        ├── _ViewImports.cshtml
        └── _ViewStart.cshtml
```


### Modelo de base de datos relacional diseñado

El modelo se compone de tablas de negocio (Sedes, Alojamientos, Temporadas, Tarifas, Reservas, ReservaDetalles, Ocupacion) y las tablas estándar de ASP.NET Core Identity (AspNetUsers, AspNetRoles, etc.) extendidas con campos adicionales.

**Tablas principales y sus relaciones** (incluir diagrama, se adjunta imagen):

- **Sedes** (Id, Nombre, Ciudad, Tipo, Descripción, Dirección) – contiene las sedes recreativas y edificios de apartamentos.
- **Alojamientos** (Id, SedeId, Nombre, CapacidadMaxima, NumeroHabitaciones, Descripción, amenities) – cada alojamiento pertenece a una sede.
- **Temporadas** (Id, Nombre, FechaInicio, FechaFin, EsAlta, EsEspecial) – define rangos de fechas con tarifas especiales (alta temporada, lunes a jueves, etc.).
- **Tarifas** (Id, AlojamientoId, TemporadaId, PersonasDesde, PersonasHasta, PrecioPorNoche, PrecioPersonaAdicional) – asocia precios a combinaciones de alojamiento, temporada y rango de personas.
- **Reservas** (Id, UsuarioId, FechaLlegada, FechaSalida, NumeroPersonas, NumeroHabitaciones, Lavanderia, Total, Estado) – cabecera de reserva, vinculada al usuario de Identity.
- **ReservaDetalles** (Id, ReservaId, AlojamientoId, PrecioPorNoche, NumeroNoches, Subtotal) – detalle de los alojamientos reservados (uno o varios por reserva).
- **Ocupacion** (Id, AlojamientoId, Fecha, ReservaId) – tabla auxiliar que permite consultas rápidas de disponibilidad, almacenando cada día ocupado.
**Relaciones clave:**

- `Alojamientos.SedeId → Sedes.Id` (1 a N)
    
- `Tarifas.AlojamientoId → Alojamientos.Id`
    
- `Tarifas.TemporadaId → Temporadas.Id`
    
- `Reservas.UsuarioId → AspNetUsers.Id`
    
- `ReservaDetalles.ReservaId → Reservas.Id`
    
- `ReservaDetalles.AlojamientoId → Alojamientos.Id`
    
- `Ocupacion.AlojamientoId → Alojamientos.Id`
    
- `Ocupacion.ReservaId → Reservas.Id`
### 4. Lógica utilizada para el manejo de disponibilidad y reservas

**Disponibilidad:**  
Se basa en la tabla `Ocupacion`, que se llena con cada noche reservada. Para consultar disponibilidad en un rango de fechas se ejecutan los procedimientos almacenados `sp_DisponibilidadPorRangoFechas` (o con número de personas). Estos SPs seleccionan los alojamientos que no tienen ninguna entrada en `Ocupacion` para el rango solicitado, y opcionalmente filtran por capacidad.

**Flujo de una reserva:**

1. El usuario autenticado selecciona fechas y número de personas en el formulario de búsqueda.
    
2. Se listan los alojamientos disponibles mediante los SPs.
    
3. Al hacer clic en "Ver precio", se invoca `VerificarDisponibilidadIdAlojamiento` que consulta la ocupación real en la BD.
    
4. Si está disponible, se llama a `sp_CalcularTarifaCancelar` que itera día a día, aplicando tarifas según temporada, y suma lavandería.
    
5. El usuario confirma, y el servicio `ReservaService.CrearReservaAsync` guarda la reserva en una transacción: inserta cabecera, detalle y crea los registros en `Ocupacion` (una fila por cada noche ocupada). El estado inicial es "Pendiente".
    
6. El usuario puede cancelar reservas pendientes, lo que elimina las ocupaciones asociadas y cambia el estado a "Cancelada".
    
### 5. Explicación general de los procedimientos almacenados desarrollados

Se implementaron 5 procedimientos almacenados para optimizar consultas complejas y cálculos:

| Nombre                                           | Parámetros                                                                                           | Función                                                                                                                                                       |
| ------------------------------------------------ | ---------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `sp_DisponibilidadPorRangoFechas`                | `@FechaInicio DATE, @FechaFin DATE`                                                                  | Devuelve alojamientos sin ocupación en el rango.                                                                                                              |
| `sp_DisponibilidadPorRangoFechasYPersonas`       | `@FechaInicio DATE, @FechaFin DATE, @NumeroPersonas INT`                                             | Igual que el anterior, pero filtra por capacidad suficiente.                                                                                                  |
| `sp_TarifasPorSitioTemporadaPersonasAlojamiento` | `@AlojamientoId INT, @Fecha DATE, @NumeroPersonas INT`                                               | Devuelve el precio por noche para un alojamiento, fecha y número de personas, considerando la temporada aplicable.                                            |
| `sp_CalcularTarifaCancelar`                      | `@AlojamientoId INT, @FechaInicio DATE, @FechaFin DATE, @NumeroPersonas INT, @IncluyeLavanderia BIT` | Calcula el costo total de la reserva (suma de precios por noche + lavandería). Maneja correctamente valores nulos (ISNULL) para evitar errores de total NULL. |
| `sp_VerificarDisponibilidadAlojamiento`          | `@AlojamientoId INT, @FechaInicio DATE, @FechaFin DATE, @NumeroPersonas INT`                         | Verifica disponibilidad en tiempo real, devuelve también la fecha de ocupación si existe.                                                                     |

Todos los SPs están escritos en T-SQL y se ejecutan mediante `FromSqlRaw` desde la capa Data.

### 6. Tecnologías, librerías o componentes utilizados

| Área               | Tecnología                   | Versión / uso                                               |
| ------------------ | ---------------------------- | ----------------------------------------------------------- |
| Framework          | .NET 8                       | SDK y runtime                                               |
| Backend            | ASP.NET Core MVC             | Controladores, vistas, Razor                                |
| ORM                | Entity Framework Core        | Database First, consultas a SPs                             |
| Base de datos      | Microsoft SQL Server 2022    | Contenedor Docker, Express Edition                          |
| Autenticación      | ASP.NET Core Identity        | Personalizado con `ApplicationUser` (campos adicionales)    |
| Correo electrónico | MailKit + MimeKit            | Envío de correos SMTP (recuperación de contraseña)          |
| Contenerización    | Docker, Docker Compose       | SQL Server y aplicación web                                 |
| Frontend           | Bootstrap 5, Bootstrap Icons | Diseño responsivo, cards, modales                           |
| JavaScript         | jQuery, AJAX                 | Verificación de disponibilidad, cálculo dinámico de tarifas |

### 7. Instrucciones necesarias para ejecutar el proyecto correctamente

#### Requisitos previos
**Ejecucion con Docker**

- Docker Desktop instalado y en ejecución (Linux o Windows con WSL2).
    
- Puerto 8080 y 1433 disponibles en la máquina anfitriona.

**Ejecucion sin docker**

- en una base de datos SQLServer ejecutar el script de base de datos de la carpeta /database/ReservasFondoXYZ_Full.sql que corresponde al script completo con los store procedures
- iniciar el proyecto cambiando las credenciales según el usuario y nombre de la base de datos en la capa web exactamente en el appsettings.json.
- Correr el proyecto con dotnet
  ```bash
	  dotnet watch run 
  ```
- entrar al puerto que se abrio en la consola, algunas veces se abre automaticamente.

#### Pasos para levantar el sistema completo

1. **extraer el proyecto** en una carpeta local.
    
2. **Abrir una terminal** en la raíz del proyecto (donde se encuentra el archivo `docker-compose.yml`).
    
3. **Ejecutar el siguiente comando** para construir y levantar todos los servicios (base de datos + inicialización + aplicación web):
    
    ```bash
    
    docker compose up --build
    ```
    
4. **Esperar** a que el contenedor `init-db` ejecute el script SQL completo. Puedes monitorear los logs con:
    
    bash
    
    docker compose logs -f init-db
    
    Cuando aparezca el mensaje `✅ Script ejecutado exitosamente`, la base de datos está lista.
    
1. **Acceder a la aplicación** en el navegador:
    
    ```text
    
    http://localhost:8080
    ```

#### Uso de la aplicación

- **Registro de nuevo usuario**: La contraseña debe contener **exactamente 4 números** (ej: 1234). Se requieren todos los campos del formulario (número de documento, nombre, fecha de nacimiento, etc.).
    
- **Inicio de sesión**: Se utiliza el número de documento y la clave de 4 dígitos. El teclado numérico virtual permite ingresar la clave de forma segura.
    
- **Consulta de disponibilidad**: Desde el menú "Buscar" o desde la página de inicio seleccionando una sede, se eligen fechas y número de personas. Los resultados se muestran como cards horizontales con botón "Ver precio".
    
- **Reserva**: Al hacer clic en "Ver precio", se verifica disponibilidad en tiempo real; si está disponible, se muestra el total y se puede confirmar la reserva.
    
- **Mis reservas**: Listado de reservas del usuario con opción de cancelar (solo pendientes) y ver detalle.
    

#### Detener el sistema
```bash

docker compose down

```
Para eliminar también los volúmenes (datos de BD), añadir `-v`.

#### Notas adicionales

- Si se desea ejecutar solo la base de datos sin la aplicación, se puede usar el archivo `docker-compose-db.yml` (proporcionado) de forma independiente.
    
- Las credenciales de la base de datos son: usuario `SA`, contraseña `Reservas2024!`.