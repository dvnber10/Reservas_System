-- ============================================
-- SCRIPT COMPLETO: Base de datos ReservasFondoXYZ
-- Incluye tablas de Identity extendidas + negocio + datos iniciales (sin usuarios)
-- ============================================

USE master;
GO

-- Eliminar base de datos si existe (opcional, comentar si no se desea borrar)
-- IF EXISTS (SELECT name FROM sys.databases WHERE name = 'ReservasFondoXYZ')
-- BEGIN
--     ALTER DATABASE ReservasFondoXYZ SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
--     DROP DATABASE ReservasFondoXYZ;
-- END
-- GO

-- Crear base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'ReservasFondoXYZ')
BEGIN
    CREATE DATABASE ReservasFondoXYZ;
END
GO

USE ReservasFondoXYZ;
GO

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- ================= TABLAS DE IDENTITY (ASPNET CORE) CON CAMPOS EXTENDIDOS =================

CREATE TABLE [AspNetUsers] (
    [Id] NVARCHAR(450) NOT NULL,
    [UserName] NVARCHAR(256) NULL,
    [NormalizedUserName] NVARCHAR(256) NULL,
    [Email] NVARCHAR(256) NULL,
    [NormalizedEmail] NVARCHAR(256) NULL,
    [EmailConfirmed] BIT NOT NULL,
    [PasswordHash] NVARCHAR(MAX) NULL,
    [SecurityStamp] NVARCHAR(MAX) NULL,
    [ConcurrencyStamp] NVARCHAR(MAX) NULL,
    [PhoneNumber] NVARCHAR(MAX) NULL,
    [PhoneNumberConfirmed] BIT NOT NULL,
    [TwoFactorEnabled] BIT NOT NULL,
    [LockoutEnd] DATETIMEOFFSET NULL,
    [LockoutEnabled] BIT NOT NULL,
    [AccessFailedCount] INT NOT NULL,
    -- Campos extendidos de ApplicationUser
    [NumeroDocumento] NVARCHAR(50) NULL,
    [NombreCompleto] NVARCHAR(200) NULL,
    [FechaNacimiento] DATE NULL,
    [Celular] NVARCHAR(20) NULL,
    [Departamento] NVARCHAR(100) NULL,
    [Municipio] NVARCHAR(100) NULL,
    [Barrio] NVARCHAR(100) NULL,
    [DireccionResidencia] NVARCHAR(200) NULL,
    [TelefonoResidencia] NVARCHAR(20) NULL,
    [PreguntaSecreta] NVARCHAR(200) NULL,
    [RespuestaSecreta] NVARCHAR(200) NULL,
    [AutorizaEmail] BIT NOT NULL DEFAULT 0,
    [AutorizaCelular] BIT NOT NULL DEFAULT 0,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetRoles] (
    [Id] NVARCHAR(450) NOT NULL,
    [Name] NVARCHAR(256) NULL,
    [NormalizedName] NVARCHAR(256) NULL,
    [ConcurrencyStamp] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetUserRoles] (
    [UserId] NVARCHAR(450) NOT NULL,
    [RoleId] NVARCHAR(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] NVARCHAR(450) NOT NULL,
    [ProviderKey] NVARCHAR(450) NOT NULL,
    [ProviderDisplayName] NVARCHAR(MAX) NULL,
    [UserId] NVARCHAR(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserClaims] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [UserId] NVARCHAR(450) NOT NULL,
    [ClaimType] NVARCHAR(MAX) NULL,
    [ClaimValue] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetRoleClaims] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [RoleId] NVARCHAR(450) NOT NULL,
    [ClaimType] NVARCHAR(MAX) NULL,
    [ClaimValue] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserTokens] (
    [UserId] NVARCHAR(450) NOT NULL,
    [LoginProvider] NVARCHAR(450) NOT NULL,
    [Name] NVARCHAR(450) NOT NULL,
    [Value] NVARCHAR(MAX) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

-- Índices para Identity
-- CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
-- CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
-- CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;

-- ================= TABLAS DE NEGOCIO =================

CREATE TABLE Sedes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Ciudad NVARCHAR(100) NOT NULL,
    Tipo NVARCHAR(20) CHECK (Tipo IN ('Recreativa', 'Apartamento')),
    Descripcion NVARCHAR(500),
    Direccion NVARCHAR(200),
    Latitud DECIMAL(10,8),
    Longitud DECIMAL(11,8)
);

CREATE TABLE Alojamientos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    SedeId INT NOT NULL FOREIGN KEY REFERENCES Sedes(Id),
    Nombre NVARCHAR(100) NOT NULL,
    CapacidadMaxima INT NOT NULL,
    NumeroHabitaciones INT NOT NULL,
    Descripcion NVARCHAR(500),
    TieneCocina BIT DEFAULT 0,
    TieneTV BIT DEFAULT 1,
    TieneBañoPrivado BIT DEFAULT 1
);

CREATE TABLE Temporadas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    FechaInicio DATE NOT NULL,
    FechaFin DATE NOT NULL,
    EsAlta BIT NOT NULL,
    EsEspecial BIT DEFAULT 0,
    DiasSemanaAplica NVARCHAR(20) NULL
);

CREATE TABLE Tarifas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AlojamientoId INT NOT NULL FOREIGN KEY REFERENCES Alojamientos(Id),
    TemporadaId INT NOT NULL FOREIGN KEY REFERENCES Temporadas(Id),
    PersonasDesde INT NOT NULL,
    PersonasHasta INT NOT NULL,
    PrecioPorNoche DECIMAL(10,2) NOT NULL,
    PrecioPersonaAdicional DECIMAL(10,2) NULL,
    Observaciones NVARCHAR(200)
);

CREATE TABLE Reservas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId NVARCHAR(450) NOT NULL,
    FechaReserva DATETIME DEFAULT GETDATE(),
    FechaLlegada DATE NOT NULL,
    FechaSalida DATE NOT NULL,
    NumeroPersonas INT NOT NULL,
    NumeroHabitaciones INT NOT NULL,
    Lavanderia BIT DEFAULT 0,
    LavanderiaPrecio DECIMAL(10,2) NULL,
    Total DECIMAL(12,2) NOT NULL,
    Estado NVARCHAR(20) DEFAULT 'Pendiente' CHECK (Estado IN ('Pendiente', 'Confirmada', 'Cancelada', 'Pagada')),
    FechaConfirmacion DATETIME NULL,
    CONSTRAINT FK_Reservas_AspNetUsers FOREIGN KEY (UsuarioId) REFERENCES AspNetUsers(Id)
);

CREATE TABLE ReservaDetalles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ReservaId INT NOT NULL FOREIGN KEY REFERENCES Reservas(Id) ON DELETE CASCADE,
    AlojamientoId INT NOT NULL FOREIGN KEY REFERENCES Alojamientos(Id),
    PrecioPorNoche DECIMAL(10,2) NOT NULL,
    NumeroNoches INT NOT NULL,
    Subtotal DECIMAL(12,2) NOT NULL
);

CREATE TABLE Ocupacion (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AlojamientoId INT NOT NULL FOREIGN KEY REFERENCES Alojamientos(Id),
    Fecha DATE NOT NULL,
    ReservaId INT NOT NULL FOREIGN KEY REFERENCES Reservas(Id),
    UNIQUE (AlojamientoId, Fecha)
);

CREATE INDEX IX_Reservas_Fechas ON Reservas(FechaLlegada, FechaSalida);
CREATE INDEX IX_Reservas_UsuarioId ON Reservas(UsuarioId);
CREATE INDEX IX_Ocupacion_Fecha ON Ocupacion(Fecha);

-- ================= DATOS INICIALES (SEDES, ALOJAMIENTOS, TEMPORADAS, TARIFAS) =================
-- Este bloque es el mismo que ejecutamos y funcionó. Se insertan solo datos de negocio, no usuarios.

-- 1. Sedes
INSERT INTO Sedes (Nombre, Ciudad, Tipo, Descripcion, Direccion) VALUES
('Villeta', 'Villeta', 'Recreativa', 'Sede recreativa en Villeta, Cundinamarca. Piscina, zonas verdes, 8 habitaciones.', 'Barrio San Jorge, Villeta'),
('El Placer', 'Fusagasugá', 'Recreativa', 'Sede recreativa en la vereda El Placer, Fusagasugá. Cabañas y alojamientos.', 'Vereda El Placer, Fusagasugá'),
('Gonzalo Morante', 'Chinchiná', 'Recreativa', 'Sede en Chinchiná, Caldas. Alojamientos y cabañas.', 'Chinchiná, Caldas'),
('Tablones', 'Palmira', 'Recreativa', 'Sede Tablones, Palmira. Alojamientos con capacidad total 24 personas.', 'Palmira, Valle del Cauca'),
('Manguruma', 'Santa fe de Antioquia', 'Recreativa', 'Sede Manguruma. Alojamientos antiguos y bloque nuevo.', 'Santa fe de Antioquia'),
('Federman', 'Bogotá', 'Recreativa', 'Sede Federman en Bogotá. Gimnasio, sauna, 4 habitaciones.', 'Bogotá D.C.'),
('Edificio Suramericana', 'Medellín', 'Apartamento', 'Apartamentos en el Edificio Suramericana, cerca de la Universidad Nacional.', 'Calle 49 B Nº 64B-15, Apto 1204, Medellín'),
('Edificio Reina 1', 'Santa Marta', 'Apartamento', 'Apartamentos en El Rodadero, Santa Marta.', 'Carrera 3 #7-85, El Rodadero, Santa Marta');

-- 2. Alojamientos (usando IDs de sedes, asumiendo que los INSERT previos ya asignaron IDs)
-- Primero declaramos variables para los IDs de sedes (los obtenemos después de insertar)
DECLARE @SedeVilleta INT = (SELECT Id FROM Sedes WHERE Nombre = 'Villeta');
DECLARE @SedePlacer INT = (SELECT Id FROM Sedes WHERE Nombre = 'El Placer');
DECLARE @SedeChinchiná INT = (SELECT Id FROM Sedes WHERE Nombre = 'Gonzalo Morante');
DECLARE @SedePalmira INT = (SELECT Id FROM Sedes WHERE Nombre = 'Tablones');
DECLARE @SedeManguruma INT = (SELECT Id FROM Sedes WHERE Nombre = 'Manguruma');
DECLARE @SedeBogota INT = (SELECT Id FROM Sedes WHERE Nombre = 'Federman');
DECLARE @SedeMedellin INT = (SELECT Id FROM Sedes WHERE Nombre = 'Edificio Suramericana');
DECLARE @SedeSantaMarta INT = (SELECT Id FROM Sedes WHERE Nombre = 'Edificio Reina 1');

-- Villeta: 8 habitaciones
DECLARE @i INT = 1;
WHILE @i <= 8
BEGIN
    INSERT INTO Alojamientos (SedeId, Nombre, CapacidadMaxima, NumeroHabitaciones, Descripcion, TieneCocina, TieneTV, TieneBañoPrivado)
    VALUES (@SedeVilleta, CONCAT('Habitación ', @i), 4, 1, 'Cama doble y un camarote, baño, nevera, TV, terraza cubierta.', 0, 1, 1);
    SET @i = @i + 1;
END

-- El Placer
INSERT INTO Alojamientos (SedeId, Nombre, CapacidadMaxima, NumeroHabitaciones, Descripcion, TieneCocina, TieneTV, TieneBañoPrivado) VALUES
(@SedePlacer, 'Alojamiento 1', 5, 2, 'Dos habitaciones: una con cama doble y sencilla, otra con cama sencilla. Baño, TV.', 0, 1, 1),
(@SedePlacer, 'Alojamiento 2', 6, 2, 'Dos habitaciones: una con cama doble, otra con 4 camas sencillas. Baño, TV.', 0, 1, 1),
(@SedePlacer, 'Alojamiento 3', 4, 1, 'Una habitación con cama doble y 2 camas sencillas. Baño, TV.', 0, 1, 1),
(@SedePlacer, 'Alojamiento 4', 5, 2, 'Similar al 1: dos habitaciones, una doble+simple, otra simple. Baño, TV.', 0, 1, 1);
SET @i = 5;
WHILE @i <= 8
BEGIN
    INSERT INTO Alojamientos (SedeId, Nombre, CapacidadMaxima, NumeroHabitaciones, Descripcion, TieneCocina, TieneTV, TieneBañoPrivado)
    VALUES (@SedePlacer, CONCAT('Cabaña ', @i), 4, 1, 'Sala con sofá cama, TV, baño, habitación con cama doble y sencilla, cocineta, nevera, terraza comedor.', 1, 1, 1);
    SET @i = @i + 1;
END

-- Gonzalo Morante (Chinchiná)
INSERT INTO Alojamientos (SedeId, Nombre, CapacidadMaxima, NumeroHabitaciones, Descripcion, TieneCocina, TieneTV, TieneBañoPrivado) VALUES
(@SedeChinchiná, 'Alojamiento 1', 4, 2, 'Cocineta, baño, TV. Hab1: dos camas sencillas + 2 adicionales. Hab2: cama doble + sencilla.', 1, 1, 1),
(@SedeChinchiná, 'Alojamiento 2', 5, 2, 'Cocineta, baño, TV. Hab1: cama doble + auxiliar doble. Hab2: dos sencillas + 2 auxiliares.', 1, 1, 1),
(@SedeChinchiná, 'Alojamiento 4', 3, 1, 'Cocineta, baño, TV. Una habitación con cama doble y una sencilla.', 1, 1, 1),
(@SedeChinchiná, 'Cabaña Tipo A (Alojamiento 3)', 4, 2, 'Cocineta, dos baños, sala comedor, TV. Hab1: cama doble. Hab2: dos sencillas + 2 auxiliares.', 1, 1, 1),
(@SedeChinchiná, 'Cabaña Tipo B (Alojamiento 5)', 3, 1, 'Cocineta, baño, sala con sofá, TV. Una habitación con cama doble y sencilla.', 1, 1, 1),
(@SedeChinchiná, 'Cabaña Tipo B (Alojamiento 6)', 3, 1, 'Cocineta, baño, sala con sofá, TV. Una habitación con cama doble y sencilla.', 1, 1, 1);

-- Tablones (Palmira)
INSERT INTO Alojamientos (SedeId, Nombre, CapacidadMaxima, NumeroHabitaciones, Descripcion, TieneCocina, TieneTV, TieneBañoPrivado) VALUES
(@SedePalmira, 'Alojamiento 1', 4, 1, 'Una habitación con cama doble y camarote. TV, baño, cocineta con nevera, comedor.', 1, 1, 1),
(@SedePalmira, 'Alojamiento 2', 4, 1, 'Igual que el 1.', 1, 1, 1),
(@SedePalmira, 'Alojamiento 3', 6, 2, 'Hab1: cama doble + camarote. Hab2: dos camarotes. Sala TV, baño, cocineta.', 1, 1, 1),
(@SedePalmira, 'Alojamiento 4', 6, 2, 'Igual que el 3.', 1, 1, 1);

-- Manguruma
INSERT INTO Alojamientos (SedeId, Nombre, CapacidadMaxima, NumeroHabitaciones, Descripcion, TieneCocina, TieneTV, TieneBañoPrivado) VALUES
(@SedeManguruma, 'Alojamiento 1', 3, 1, 'Cama doble + camarote. Baño, terraza, TV.', 0, 1, 1),
(@SedeManguruma, 'Alojamiento 2', 4, 1, 'Cama doble + camarote + sofá cama. Baño, terraza, TV.', 0, 1, 1),
(@SedeManguruma, 'Alojamiento 3', 4, 1, 'Igual que el 2.', 0, 1, 1);
SET @i = 1;
WHILE @i <= 8
BEGIN
    INSERT INTO Alojamientos (SedeId, Nombre, CapacidadMaxima, NumeroHabitaciones, Descripcion, TieneCocina, TieneTV, TieneBañoPrivado)
    VALUES (@SedeManguruma, CONCAT('Nuevo Alojamiento ', @i), 4, 1, 'Dos camas gemelas + camarote, baño, terraza-comedor, cocina, nevera, TV.', 1, 1, 1);
    SET @i = @i + 1;
END

-- Federman (Bogotá)
SET @i = 1;
WHILE @i <= 4
BEGIN
    INSERT INTO Alojamientos (SedeId, Nombre, CapacidadMaxima, NumeroHabitaciones, Descripcion, TieneCocina, TieneTV, TieneBañoPrivado)
    VALUES (@SedeBogota, CONCAT('Habitación ', @i), 2, 1, 'Habitación estándar, baño privado, TV.', 0, 1, 1);
    SET @i = @i + 1;
END

-- Medellín
INSERT INTO Alojamientos (SedeId, Nombre, CapacidadMaxima, NumeroHabitaciones, Descripcion, TieneCocina, TieneTV, TieneBañoPrivado) VALUES
(@SedeMedellin, 'Habitación 1', 2, 1, '2 camas sencillas y baño privado.', 0, 1, 1),
(@SedeMedellin, 'Habitación 2', 2, 1, '2 camas sencillas.', 0, 1, 0),
(@SedeMedellin, 'Habitación 3', 2, 1, '2 camas sencillas.', 0, 1, 0),
(@SedeMedellin, 'Habitación 4', 2, 1, '2 camas sencillas.', 0, 1, 0),
(@SedeMedellin, 'Habitación 5', 1, 1, '1 cama sencilla y baño privado.', 0, 1, 1);

-- Santa Marta
INSERT INTO Alojamientos (SedeId, Nombre, CapacidadMaxima, NumeroHabitaciones, Descripcion, TieneCocina, TieneTV, TieneBañoPrivado) VALUES
(@SedeSantaMarta, 'Apartamento 202', 8, 3, 'Sala comedor, cocina, 2 baños, tres habitaciones, parqueo.', 1, 1, 1),
(@SedeSantaMarta, 'Apartamento 301', 6, 2, 'Sala comedor, cocina, 1 baño, dos habitaciones, parqueo.', 1, 1, 1),
(@SedeSantaMarta, 'Apartamento 401', 6, 2, 'Sala comedor, cocina, 1 baño, dos habitaciones, parqueo.', 1, 1, 1);

-- 3. Temporadas
INSERT INTO Temporadas (Nombre, FechaInicio, FechaFin, EsAlta, EsEspecial, DiasSemanaAplica) VALUES
('Semana Santa', '2025-04-13', '2025-04-20', 1, 0, NULL),
('Vacaciones Junio-Julio', '2025-06-15', '2025-07-15', 1, 0, NULL),
('Vacaciones Diciembre-Enero', '2025-12-15', '2026-01-15', 1, 0, NULL),
('Lunes a Jueves (excepto festivos)', '2025-01-01', '2025-12-31', 0, 1, 'MON,TUE,WED,THU'),
('Tarifa Base', '2020-01-01', '2030-12-31', 0, 0, NULL);

-- 4. Tarifas
DECLARE @TempEspecialId INT = (SELECT Id FROM Temporadas WHERE Nombre = 'Lunes a Jueves (excepto festivos)');
DECLARE @TempBaseId INT = (SELECT Id FROM Temporadas WHERE Nombre = 'Tarifa Base');

-- Tarifa especial para recreativas
INSERT INTO Tarifas (AlojamientoId, TemporadaId, PersonasDesde, PersonasHasta, PrecioPorNoche, PrecioPersonaAdicional, Observaciones)
SELECT a.Id, @TempEspecialId, 1, 4,
       CASE WHEN a.NumeroHabitaciones = 1 THEN 27000 ELSE 37000 END,
       CASE WHEN a.CapacidadMaxima > 4 THEN 11000 ELSE NULL END,
       'Tarifa especial lunes a jueves'
FROM Alojamientos a
INNER JOIN Sedes s ON a.SedeId = s.Id
WHERE s.Tipo = 'Recreativa';

-- Tarifa base para recreativas
INSERT INTO Tarifas (AlojamientoId, TemporadaId, PersonasDesde, PersonasHasta, PrecioPorNoche, PrecioPersonaAdicional, Observaciones)
SELECT a.Id, @TempBaseId, 1, 4,
       CASE WHEN a.NumeroHabitaciones = 1 THEN 70000 ELSE 90000 END,
       CASE WHEN a.CapacidadMaxima > 4 THEN 16000 ELSE NULL END,
       'Tarifa base (día ordinario)'
FROM Alojamientos a
INNER JOIN Sedes s ON a.SedeId = s.Id
WHERE s.Tipo = 'Recreativa';

-- Medellín (apartamentos)
INSERT INTO Tarifas (AlojamientoId, TemporadaId, PersonasDesde, PersonasHasta, PrecioPorNoche, Observaciones)
SELECT a.Id, @TempBaseId, 1, 1, 63000, 'Una persona'
FROM Alojamientos a
INNER JOIN Sedes s ON a.SedeId = s.Id
WHERE s.Nombre = 'Edificio Suramericana'
UNION ALL
SELECT a.Id, @TempBaseId, 2, 2, 75000, 'Dos personas'
FROM Alojamientos a
INNER JOIN Sedes s ON a.SedeId = s.Id
WHERE s.Nombre = 'Edificio Suramericana';

-- Santa Marta (baja temporada)
INSERT INTO Tarifas (AlojamientoId, TemporadaId, PersonasDesde, PersonasHasta, PrecioPorNoche, Observaciones)
SELECT a.Id, @TempBaseId, 1, a.CapacidadMaxima,
       CASE WHEN a.Nombre = 'Apartamento 202' THEN 103000 ELSE 89000 END,
       'Baja temporada'
FROM Alojamientos a
INNER JOIN Sedes s ON a.SedeId = s.Id
WHERE s.Nombre = 'Edificio Reina 1';

-- Santa Marta (alta temporada)
INSERT INTO Tarifas (AlojamientoId, TemporadaId, PersonasDesde, PersonasHasta, PrecioPorNoche, Observaciones)
SELECT a.Id, t.Id, 1, a.CapacidadMaxima,
       CASE WHEN a.Nombre = 'Apartamento 202' THEN 143000 ELSE 124000 END,
       'Alta temporada'
FROM Alojamientos a
CROSS JOIN (SELECT Id FROM Temporadas WHERE EsAlta = 1 AND EsEspecial = 0) t
INNER JOIN Sedes s ON a.SedeId = s.Id
WHERE s.Nombre = 'Edificio Reina 1';

PRINT 'Base de datos y datos iniciales creados correctamente. (No se incluyen usuarios)';
GO

-- ================= STORED PROCEDURES =================
GO

-- 1. SP_DisponibilidadPorRangoFechas
CREATE OR ALTER PROCEDURE sp_DisponibilidadPorRangoFechas
    @FechaInicio DATE,
    @FechaFin DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT a.Id, a.SedeId, a.Nombre, a.CapacidadMaxima, a.NumeroHabitaciones,
           s.Nombre AS SedeNombre, s.Ciudad, s.Tipo
    FROM Alojamientos a
    INNER JOIN Sedes s ON a.SedeId = s.Id
    WHERE NOT EXISTS (
        SELECT 1 FROM Ocupacion o
        WHERE o.AlojamientoId = a.Id
          AND o.Fecha BETWEEN @FechaInicio AND @FechaFin
    )
    ORDER BY s.Nombre, a.Nombre;
END
GO

-- 2. SP_DisponibilidadPorRangoFechasYPersonas
CREATE OR ALTER PROCEDURE sp_DisponibilidadPorRangoFechasYPersonas
    @FechaInicio DATE,
    @FechaFin DATE,
    @NumeroPersonas INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT a.Id, a.SedeId, a.Nombre, a.CapacidadMaxima, a.NumeroHabitaciones,
           s.Nombre AS SedeNombre, s.Ciudad, s.Tipo
    FROM Alojamientos a
    INNER JOIN Sedes s ON a.SedeId = s.Id
    WHERE a.CapacidadMaxima >= @NumeroPersonas
      AND NOT EXISTS (
          SELECT 1 FROM Ocupacion o
          WHERE o.AlojamientoId = a.Id
            AND o.Fecha BETWEEN @FechaInicio AND @FechaFin
      )
    ORDER BY s.Nombre, a.CapacidadMaxima;
END
GO

-- 3. SP_TarifasPorSitioTemporadaPersonasAlojamiento
CREATE OR ALTER PROCEDURE sp_TarifasPorSitioTemporadaPersonasAlojamiento
    @AlojamientoId INT,
    @Fecha DATE,
    @NumeroPersonas INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @TemporadaId INT;
    SELECT TOP 1 @TemporadaId = Id
    FROM Temporadas
    WHERE @Fecha BETWEEN FechaInicio AND FechaFin
    ORDER BY EsAlta DESC, EsEspecial DESC;

    SELECT TOP 1 PrecioPorNoche, PrecioPersonaAdicional
    FROM Tarifas
    WHERE AlojamientoId = @AlojamientoId
      AND (TemporadaId = @TemporadaId OR TemporadaId IS NULL)
      AND @NumeroPersonas BETWEEN PersonasDesde AND PersonasHasta
    ORDER BY PersonasDesde DESC;

    -- Si no se encuentra, devolver valores por defecto según número de habitaciones
    IF @@ROWCOUNT = 0
    BEGIN
        DECLARE @NumHabitaciones INT = (SELECT NumeroHabitaciones FROM Alojamientos WHERE Id = @AlojamientoId);
        IF @NumHabitaciones = 1
            SELECT 70000 AS PrecioPorNoche, 16000 AS PrecioPersonaAdicional;
        ELSE
            SELECT 90000 AS PrecioPorNoche, 16000 AS PrecioPersonaAdicional;
    END
END
GO

-- 4. SP_CalcularTarifaCancelar.
CREATE OR ALTER PROCEDURE sp_CalcularTarifaCancelar
    @AlojamientoId INT,
    @FechaInicio DATE,
    @FechaFin DATE,
    @NumeroPersonas INT,
    @IncluyeLavanderia BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Total DECIMAL(12,2) = 0;
    DECLARE @CurrentDate DATE = @FechaInicio;
    DECLARE @PrecioNoche DECIMAL(10,2);
    DECLARE @PrecioAdicional DECIMAL(10,2);
    DECLARE @NumHabitaciones INT;
    DECLARE @LavanderiaPrecio DECIMAL(10,2) = 0;
    DECLARE @PersonasExtra INT;

    SELECT @NumHabitaciones = NumeroHabitaciones FROM Alojamientos WHERE Id = @AlojamientoId;

    IF @IncluyeLavanderia = 1
        SET @LavanderiaPrecio = 18000;

    WHILE @CurrentDate < @FechaFin
    BEGIN
        DECLARE @TemporadaId INT;
        SELECT TOP 1 @TemporadaId = Id
        FROM Temporadas
        WHERE @CurrentDate BETWEEN FechaInicio AND FechaFin
        ORDER BY EsAlta DESC, EsEspecial DESC;

        SELECT TOP 1 @PrecioNoche = PrecioPorNoche, @PrecioAdicional = PrecioPersonaAdicional
        FROM Tarifas
        WHERE AlojamientoId = @AlojamientoId
          AND (TemporadaId = @TemporadaId OR TemporadaId IS NULL)
          AND @NumeroPersonas BETWEEN PersonasDesde AND PersonasHasta
        ORDER BY PersonasDesde DESC;

        IF @PrecioNoche IS NULL
        BEGIN
            IF @NumHabitaciones = 1
                SET @PrecioNoche = 70000;
            ELSE
                SET @PrecioNoche = 90000;
            SET @PrecioAdicional = 16000;
        END

        SET @PersonasExtra = 0;
        IF @NumeroPersonas > 4 AND @PrecioAdicional IS NOT NULL
            SET @PersonasExtra = @NumeroPersonas - 4;

        -- 🔧 CORRECCIÓN: evitar NULL en el cálculo
        SET @Total = @Total + (@PrecioNoche + ISNULL(@PrecioAdicional * @PersonasExtra, 0));

        SET @CurrentDate = DATEADD(DAY, 1, @CurrentDate);
    END

    SET @Total = @Total + @LavanderiaPrecio;

    SELECT @Total AS Total,
           @LavanderiaPrecio AS LavanderiaPrecio,
           DATEDIFF(DAY, @FechaInicio, @FechaFin) AS NumeroNoches;
END
GO

CREATE OR ALTER PROCEDURE sp_VerificarDisponibilidadAlojamiento
(
    @AlojamientoId INT,
    @FechaInicio DATE,
    @FechaFin DATE,
    @NumeroPersonas INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CapacidadMaxima INT;

    -- Obtener capacidad máxima del alojamiento
    SELECT @CapacidadMaxima = CapacidadMaxima
    FROM Alojamientos
    WHERE Id = @AlojamientoId;

    -- Validar si existe el alojamiento
    IF @CapacidadMaxima IS NULL
    BEGIN
        SELECT
            CAST(0 AS BIT) AS Disponible,
            'NO_EXISTE' AS Estado,
            NULL AS OcupadaHasta,
            NULL AS FechaReservaInicio,
            NULL AS FechaReservaFin;

        RETURN;
    END

    -- Validar capacidad
    IF @NumeroPersonas > @CapacidadMaxima
    BEGIN
        SELECT
            CAST(0 AS BIT) AS Disponible,
            'CAPACIDAD_EXCEDIDA' AS Estado,
            NULL AS OcupadaHasta,
            NULL AS FechaReservaInicio,
            NULL AS FechaReservaFin;

        RETURN;
    END

    -- Verificar conflictos de fechas
    IF EXISTS
    (
        SELECT 1
        FROM Reservas R
        INNER JOIN ReservaDetalles RD
            ON RD.ReservaId = R.Id
        WHERE RD.AlojamientoId = @AlojamientoId
          AND R.Estado IN ('Pendiente', 'Confirmada')
          AND (
                @FechaInicio < R.FechaSalida
                AND @FechaFin > R.FechaLlegada
          )
    )
    BEGIN
        SELECT TOP 1
            CAST(0 AS BIT) AS Disponible,
            'OCUPADO' AS Estado,
            R.FechaSalida AS OcupadaHasta,
            R.FechaLlegada AS FechaReservaInicio,
            R.FechaSalida AS FechaReservaFin
        FROM Reservas R
        INNER JOIN ReservaDetalles RD
            ON RD.ReservaId = R.Id
        WHERE RD.AlojamientoId = @AlojamientoId
          AND R.Estado IN ('Pendiente', 'Confirmada')
          AND (
                @FechaInicio < R.FechaSalida
                AND @FechaFin > R.FechaLlegada
          )
        ORDER BY R.FechaSalida DESC;

        RETURN;
    END

    -- Disponible
    SELECT
        CAST(1 AS BIT) AS Disponible,
        'DISPONIBLE' AS Estado,
        NULL AS OcupadaHasta,
        NULL AS FechaReservaInicio,
        NULL AS FechaReservaFin;
END
GO