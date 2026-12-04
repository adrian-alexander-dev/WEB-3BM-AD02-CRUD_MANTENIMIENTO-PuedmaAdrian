-- AD02 - CRUD de mantenimientos de vehiculos
-- Crea la base de datos, tablas, relaciones y datos iniciales.

IF DB_ID('TallerAutomotrizAD02') IS NULL
    CREATE DATABASE TallerAutomotrizAD02;
GO

USE TallerAutomotrizAD02;
GO

IF OBJECT_ID('dbo.Mantenimientos') IS NOT NULL DROP TABLE dbo.Mantenimientos;
IF OBJECT_ID('dbo.TiposMantenimiento') IS NOT NULL DROP TABLE dbo.TiposMantenimiento;
IF OBJECT_ID('dbo.EstadosMantenimiento') IS NOT NULL DROP TABLE dbo.EstadosMantenimiento; -- limpia una version anterior del script
IF OBJECT_ID('dbo.Vehiculos') IS NOT NULL DROP TABLE dbo.Vehiculos;
GO

CREATE TABLE dbo.Vehiculos (
    Id          INT IDENTITY(1,1) CONSTRAINT PK_Vehiculos PRIMARY KEY,
    Placa       VARCHAR(10)  NOT NULL CONSTRAINT UQ_Vehiculos_Placa UNIQUE,
    Marca       NVARCHAR(50)  NOT NULL,
    Modelo      NVARCHAR(50)  NOT NULL,
    Anio        INT          NOT NULL CONSTRAINT CK_Vehiculos_Anio CHECK (Anio BETWEEN 1900 AND 2100),
    Kilometraje INT          NOT NULL CONSTRAINT CK_Vehiculos_Km CHECK (Kilometraje >= 0)
);

CREATE TABLE dbo.TiposMantenimiento (
    Id          INT IDENTITY(1,1) CONSTRAINT PK_TiposMantenimiento PRIMARY KEY,
    Nombre      NVARCHAR(80)  NOT NULL CONSTRAINT UQ_TiposMantenimiento_Nombre UNIQUE,
    Descripcion NVARCHAR(250) NULL
);

CREATE TABLE dbo.Mantenimientos (
    Id                  INT IDENTITY(1,1) CONSTRAINT PK_Mantenimientos PRIMARY KEY,
    IdVehiculo          INT          NOT NULL CONSTRAINT FK_Mantenimientos_Vehiculos REFERENCES dbo.Vehiculos(Id),
    IdTipoMantenimiento INT          NOT NULL CONSTRAINT FK_Mantenimientos_Tipos REFERENCES dbo.TiposMantenimiento(Id),
    -- Datos del cliente y del turno que pide el formulario de solicitud del AD01
    ClienteNombre       NVARCHAR(100) NOT NULL,
    ClienteCorreo       NVARCHAR(100) NOT NULL,
    ClienteTelefono     VARCHAR(10)   NOT NULL CONSTRAINT CK_Mantenimientos_Telefono CHECK (ClienteTelefono NOT LIKE '%[^0-9]%' AND LEN(ClienteTelefono) = 10),
    Atencion            NVARCHAR(10)  NOT NULL CONSTRAINT DF_Mantenimientos_Atencion DEFAULT N'Normal'
                        CONSTRAINT CK_Mantenimientos_Atencion CHECK (Atencion IN (N'Normal', N'Urgente')),
    ServiciosAdicionales NVARCHAR(200) NULL,
    Fecha               DATE         NOT NULL,
    Hora                TIME(0)      NOT NULL,
    Kilometraje         INT          NOT NULL CONSTRAINT CK_Mantenimientos_Km CHECK (Kilometraje >= 0),
    -- El estado se elige con radio buttons, por eso no necesita tabla de catálogo
    Estado              NVARCHAR(20)  NOT NULL CONSTRAINT DF_Mantenimientos_Estado DEFAULT N'Pendiente'
                        CONSTRAINT CK_Mantenimientos_Estado CHECK (Estado IN (N'Pendiente', N'En revisión', N'En proceso', N'Finalizado', N'Cancelado')),
    Observaciones       NVARCHAR(500) NULL
);
GO

INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje) VALUES
('PBA-1234', 'Chevrolet', 'Aveo',    2015, 120000),
('PCD-5678', 'Toyota',    'Corolla', 2019,  65000),
('PEF-9012', 'Kia',       'Rio',     2021,  32000),
('PGH-3456', 'Hyundai',   'Tucson',  2018,  88000),
('PIJ-7890', 'Mazda',     'CX-5',    2022,  15000);

INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion) VALUES
(N'Mantenimiento Preventivo', N'Revisión de llantas, suspensión, filtros y niveles'),
(N'Cambio de Aceite',         N'Cambio de aceite y filtro con la medida recomendada para el motor'),
(N'Frenos',                   N'Cambio de pastillas, revisión de discos y líquido de frenos'),
(N'Revisión General',         N'Diagnóstico completo del motor, la batería y la parte eléctrica'),
(N'Alineación y Balanceo',    N'Alineación de dirección y balanceo de ruedas');

INSERT INTO dbo.Mantenimientos (IdVehiculo, IdTipoMantenimiento, ClienteNombre, ClienteCorreo, ClienteTelefono, Atencion, ServiciosAdicionales, Fecha, Hora, Kilometraje, Estado, Observaciones) VALUES
(1, 2, N'María López', N'maria@gmail.com',  '0991234567', N'Normal',  N'Lavado',         '2026-11-20', '09:00', 120000, N'Finalizado', N'Aceite sintético 10W-30'),
(2, 3, N'Pedro Gomez', N'pedro@correo.com', '0987654321', N'Urgente', NULL,              '2026-12-05', '14:30',  65000, N'Pendiente',  N'Chillan los frenos al detenerse');
GO
