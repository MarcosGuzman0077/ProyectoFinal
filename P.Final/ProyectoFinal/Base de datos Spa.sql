

Create database SpaDB

Use SpaDB
GO

CREATE TABLE Citas (
    CitaID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    PacienteID INT NOT NULL,
    Fecha DATETIME NOT NULL,
    Hora TIME(7) NOT NULL,
    ServicioID INT NOT NULL,
    TerapeutaID INT NOT NULL,

    -- Claves foráneas
    CONSTRAINT FK_Citas_Paciente FOREIGN KEY (PacienteID)
        REFERENCES Pacientes(PacienteID),

    CONSTRAINT FK_Citas_Servicio FOREIGN KEY (ServicioID)
        REFERENCES Servicios(ServicioID),

    CONSTRAINT FK_Citas_Terapeuta FOREIGN KEY (TerapeutaID)
        REFERENCES Terapeutas(TerapeutaID)
);


CREATE TABLE Pacientes (
    PacienteID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(MAX) NULL,
    Telefono NVARCHAR(MAX) NULL
);


CREATE TABLE Servicios (
    ServicioID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(MAX) NULL,
    Precio DECIMAL(18,2) NOT NULL,
    DuracionMinutos INT NOT NULL
);


CREATE TABLE Terapeutas (
    TerapeutaID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(MAX) NULL
);

CREATE TABLE __MigrationHistory (
    MigrationId NVARCHAR(150) NOT NULL,
    ContextKey NVARCHAR(300) NOT NULL,
    Model VARBINARY(MAX) NOT NULL,
    ProductVersion NVARCHAR(32) NOT NULL,
    CONSTRAINT PK_MigrationHistory PRIMARY KEY (MigrationId, ContextKey)
);



Select * from Citas
select * from Servicios
select * from Pacientes
select * from Terapeutas
