-- LibroTrueque: ejecutar completo en SSMS (SQL Server 2016 o mayor)
IF DB_ID('LibroTrueque') IS NULL CREATE DATABASE LibroTrueque;
GO
USE LibroTrueque;
GO

DROP TABLE IF EXISTS Intercambios;
DROP TABLE IF EXISTS LibrosNecesitados;
DROP TABLE IF EXISTS Libros;
DROP TABLE IF EXISTS Usuarios;
GO

CREATE TABLE Usuarios (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    Nombre     NVARCHAR(100) NOT NULL,
    Correo     NVARCHAR(150) NOT NULL UNIQUE,
    Telefono   NVARCHAR(20)  NOT NULL,
    Contrasena NVARCHAR(100) NOT NULL
);

CREATE TABLE Libros (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId    INT NOT NULL REFERENCES Usuarios(Id),
    Titulo       NVARCHAR(150) NOT NULL,
    Materia      NVARCHAR(80)  NOT NULL,
    Grado        NVARCHAR(30)  NOT NULL,
    Editorial    NVARCHAR(80)  NOT NULL,
    EstadoFisico NVARCHAR(10)  NOT NULL CHECK (EstadoFisico IN ('Nuevo', 'Bueno', 'Usado')),
    Disponible   BIT NOT NULL DEFAULT 1   -- 1 = disponible, 0 = intercambiado
);

CREATE TABLE LibrosNecesitados (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId INT NOT NULL REFERENCES Usuarios(Id),
    Titulo    NVARCHAR(150) NOT NULL,
    Materia   NVARCHAR(80)  NOT NULL,
    Grado     NVARCHAR(30)  NOT NULL
);

CREATE TABLE Intercambios (
    Id                INT IDENTITY(1,1) PRIMARY KEY,
    LibroSolicitadoId INT NOT NULL REFERENCES Libros(Id),
    LibroOfrecidoId   INT NOT NULL REFERENCES Libros(Id),
    SolicitanteId     INT NOT NULL REFERENCES Usuarios(Id),
    Estado            NVARCHAR(10) NOT NULL DEFAULT 'Pendiente'
                      CHECK (Estado IN ('Pendiente', 'Aceptado', 'Rechazado')),
    Fecha             DATETIME NOT NULL DEFAULT GETDATE(),
    CHECK (LibroSolicitadoId <> LibroOfrecidoId)
);
GO

-- Datos de prueba (contraseña de los tres usuarios: Clave123)
INSERT INTO Usuarios (Nombre, Correo, Telefono, Contrasena) VALUES
(N'Ana Pérez',       'ana@correo.com',   '809-555-0101', 'Clave123'),
(N'Luis Gómez',      'luis@correo.com',  '809-555-0102', 'Clave123'),
(N'María Rodríguez', 'maria@correo.com', '809-555-0103', 'Clave123');

INSERT INTO Libros (UsuarioId, Titulo, Materia, Grado, Editorial, EstadoFisico) VALUES
(1, N'Matemática 4',         N'Matemática',         '4to Primaria', 'Santillana', 'Bueno'),
(1, N'Lengua Española 4',    N'Lengua Española',    '4to Primaria', 'Santillana', 'Nuevo'),
(2, N'Ciencias Naturales 5', N'Ciencias Naturales', '5to Primaria', 'Susaeta',    'Usado'),
(2, N'Matemática 5',         N'Matemática',         '5to Primaria', 'Santillana', 'Bueno'),
(3, N'Ciencias Sociales 4',  N'Ciencias Sociales',  '4to Primaria', 'Norma',      'Bueno');

INSERT INTO LibrosNecesitados (UsuarioId, Titulo, Materia, Grado) VALUES
(1, N'Matemática 5', N'Matemática', '5to Primaria'),
(2, N'Matemática 4', N'Matemática', '4to Primaria');

-- Propuesta de prueba: Luis ofrece su libro 4 por el libro 1 de Ana
INSERT INTO Intercambios (LibroSolicitadoId, LibroOfrecidoId, SolicitanteId) VALUES (1, 4, 2);
GO
