USE [master]
GO
/****** Object:  Database [SistemaAutobuses]    Script Date: 20/8/2026 8:47:15 p. m. ******/
CREATE DATABASE [SistemaAutobuses]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'SistemaAutobuses', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\SistemaAutobuses.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'SistemaAutobuses_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\SistemaAutobuses_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [SistemaAutobuses] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [SistemaAutobuses].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [SistemaAutobuses] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET ARITHABORT OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [SistemaAutobuses] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [SistemaAutobuses] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET  ENABLE_BROKER 
GO
ALTER DATABASE [SistemaAutobuses] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [SistemaAutobuses] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET RECOVERY FULL 
GO
ALTER DATABASE [SistemaAutobuses] SET  MULTI_USER 
GO
ALTER DATABASE [SistemaAutobuses] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [SistemaAutobuses] SET DB_CHAINING OFF 
GO
ALTER DATABASE [SistemaAutobuses] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [SistemaAutobuses] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [SistemaAutobuses] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [SistemaAutobuses] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
EXEC sys.sp_db_vardecimal_storage_format N'SistemaAutobuses', N'ON'
GO
ALTER DATABASE [SistemaAutobuses] SET QUERY_STORE = ON
GO
ALTER DATABASE [SistemaAutobuses] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [SistemaAutobuses]
GO
/****** Object:  Table [dbo].[Asignaciones]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Asignaciones](
	[IdAsignacion] [int] IDENTITY(1,1) NOT NULL,
	[IdChofer] [int] NOT NULL,
	[IdAutobus] [int] NOT NULL,
	[IdRuta] [int] NOT NULL,
	[FechaAsignacion] [datetime] NOT NULL,
	[Estado] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdAsignacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Autobuses]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Autobuses](
	[IdAutobus] [int] IDENTITY(1,1) NOT NULL,
	[Marca] [varchar](50) NOT NULL,
	[Modelo] [varchar](50) NOT NULL,
	[Placa] [varchar](20) NOT NULL,
	[Color] [varchar](30) NOT NULL,
	[Anio] [int] NOT NULL,
	[Estado] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdAutobus] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Placa] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Choferes]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Choferes](
	[IdChofer] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [varchar](50) NOT NULL,
	[Apellido] [varchar](50) NOT NULL,
	[FechaNacimiento] [date] NOT NULL,
	[Cedula] [varchar](20) NOT NULL,
	[Estado] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdChofer] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Cedula] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Rutas]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Rutas](
	[IdRuta] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [varchar](100) NOT NULL,
	[Estado] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdRuta] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Usuarios]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Usuarios](
	[IdUsuario] [int] IDENTITY(1,1) NOT NULL,
	[NombreUsuario] [varchar](50) NOT NULL,
	[Clave] [varchar](100) NOT NULL,
	[Rol] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdUsuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[NombreUsuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Asignaciones] ADD  DEFAULT (getdate()) FOR [FechaAsignacion]
GO
ALTER TABLE [dbo].[Asignaciones] ADD  DEFAULT ('Activa') FOR [Estado]
GO
ALTER TABLE [dbo].[Autobuses] ADD  DEFAULT ('Disponible') FOR [Estado]
GO
ALTER TABLE [dbo].[Choferes] ADD  DEFAULT ('Disponible') FOR [Estado]
GO
ALTER TABLE [dbo].[Rutas] ADD  DEFAULT ('Disponible') FOR [Estado]
GO
ALTER TABLE [dbo].[Asignaciones]  WITH CHECK ADD  CONSTRAINT [FK_Asignacion_Autobus] FOREIGN KEY([IdAutobus])
REFERENCES [dbo].[Autobuses] ([IdAutobus])
GO
ALTER TABLE [dbo].[Asignaciones] CHECK CONSTRAINT [FK_Asignacion_Autobus]
GO
ALTER TABLE [dbo].[Asignaciones]  WITH CHECK ADD  CONSTRAINT [FK_Asignacion_Chofer] FOREIGN KEY([IdChofer])
REFERENCES [dbo].[Choferes] ([IdChofer])
GO
ALTER TABLE [dbo].[Asignaciones] CHECK CONSTRAINT [FK_Asignacion_Chofer]
GO
ALTER TABLE [dbo].[Asignaciones]  WITH CHECK ADD  CONSTRAINT [FK_Asignacion_Ruta] FOREIGN KEY([IdRuta])
REFERENCES [dbo].[Rutas] ([IdRuta])
GO
ALTER TABLE [dbo].[Asignaciones] CHECK CONSTRAINT [FK_Asignacion_Ruta]
GO
/****** Object:  StoredProcedure [dbo].[sp_Asignacion_Crear]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Asignacion_Crear]
    @IdChofer INT,
    @IdAutobus INT,
    @IdRuta INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Choferes WHERE IdChofer = @IdChofer AND Estado = 'Disponible')
    BEGIN
        RAISERROR('El chofer no esta disponible.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Autobuses WHERE IdAutobus = @IdAutobus AND Estado = 'Disponible')
    BEGIN
        RAISERROR('El autobus no esta disponible.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Rutas WHERE IdRuta = @IdRuta AND Estado = 'Disponible')
    BEGIN
        RAISERROR('La ruta no esta disponible.', 16, 1);
        RETURN;
    END;

    BEGIN TRANSACTION;

    INSERT INTO dbo.Asignaciones (IdChofer, IdAutobus, IdRuta)
    VALUES (@IdChofer, @IdAutobus, @IdRuta);

    UPDATE dbo.Choferes SET Estado = 'Ocupado' WHERE IdChofer = @IdChofer;
    UPDATE dbo.Autobuses SET Estado = 'Ocupado' WHERE IdAutobus = @IdAutobus;
    UPDATE dbo.Rutas SET Estado = 'Ocupada' WHERE IdRuta = @IdRuta;

    COMMIT TRANSACTION;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Asignacion_Liberar]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Asignacion_Liberar]
    @IdAsignacion INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @IdChofer INT, @IdAutobus INT, @IdRuta INT;

    SELECT 
        @IdChofer = IdChofer,
        @IdAutobus = IdAutobus,
        @IdRuta = IdRuta
    FROM dbo.Asignaciones
    WHERE IdAsignacion = @IdAsignacion;

    IF @IdChofer IS NOT NULL
    BEGIN
        BEGIN TRANSACTION;

        UPDATE dbo.Choferes SET Estado = 'Disponible' WHERE IdChofer = @IdChofer;
        UPDATE dbo.Autobuses SET Estado = 'Disponible' WHERE IdAutobus = @IdAutobus;
        UPDATE dbo.Rutas SET Estado = 'Disponible' WHERE IdRuta = @IdRuta;

        DELETE FROM dbo.Asignaciones WHERE IdAsignacion = @IdAsignacion;

        COMMIT TRANSACTION;
    END
    ELSE
    BEGIN
        RAISERROR('La asignación especificada no existe.', 16, 1);
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Asignacion_Listar]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ---------------------------------------------
-- MÓDULO ASIGNACIONES
-- ---------------------------------------------
CREATE   PROCEDURE [dbo].[sp_Asignacion_Listar]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        A.IdAsignacion,
        A.FechaAsignacion,
        (C.Nombre + ' ' + C.Apellido) AS Chofer,
        (B.Marca + ' ' + B.Modelo + ' (' + B.Placa + ')') AS Autobus,
        R.Nombre AS Ruta,
        A.Estado
    FROM dbo.Asignaciones A
    INNER JOIN dbo.Choferes C ON A.IdChofer = C.IdChofer
    INNER JOIN dbo.Autobuses B ON A.IdAutobus = B.IdAutobus
    INNER JOIN dbo.Rutas R ON A.IdRuta = R.IdRuta
    ORDER BY A.FechaAsignacion DESC;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Autobus_Actualizar]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Autobus_Actualizar]
    @IdAutobus INT,
    @Marca VARCHAR(50),
    @Modelo VARCHAR(50),
    @Placa VARCHAR(20),
    @Color VARCHAR(30),
    @Anio INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Autobuses
    SET Marca = @Marca, Modelo = @Modelo, Placa = @Placa, Color = @Color, Anio = @Anio
    WHERE IdAutobus = @IdAutobus;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Autobus_Eliminar]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Autobus_Eliminar]
    @IdAutobus INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Autobuses WHERE IdAutobus = @IdAutobus;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Autobus_Insertar]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Autobus_Insertar]
    @Marca VARCHAR(50),
    @Modelo VARCHAR(50),
    @Placa VARCHAR(20),
    @Color VARCHAR(30),
    @Anio INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Autobuses (Marca, Modelo, Placa, Color, Anio)
    VALUES (@Marca, @Modelo, @Placa, @Color, @Anio);
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Autobus_Listar]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ---------------------------------------------
-- MÓDULO AUTOBUSes
-- ---------------------------------------------
CREATE   PROCEDURE [dbo].[sp_Autobus_Listar]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdAutobus, Marca, Modelo, Placa, Color, Anio, Estado FROM dbo.Autobuses;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Autobuses_Disponibles]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Autobuses_Disponibles]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdAutobus, Marca, Modelo, Placa FROM dbo.Autobuses WHERE Estado = 'Disponible';
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Chofer_Actualizar]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Chofer_Actualizar]
    @IdChofer INT,
    @Nombre VARCHAR(50),
    @Apellido VARCHAR(50),
    @FechaNacimiento DATE,
    @Cedula VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Choferes
    SET Nombre = @Nombre, Apellido = @Apellido, FechaNacimiento = @FechaNacimiento, Cedula = @Cedula
    WHERE IdChofer = @IdChofer;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Chofer_Eliminar]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Chofer_Eliminar]
    @IdChofer INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Choferes WHERE IdChofer = @IdChofer;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Chofer_Insertar]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Chofer_Insertar]
    @Nombre VARCHAR(50),
    @Apellido VARCHAR(50),
    @FechaNacimiento DATE,
    @Cedula VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Choferes (Nombre, Apellido, FechaNacimiento, Cedula)
    VALUES (@Nombre, @Apellido, @FechaNacimiento, @Cedula);
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Chofer_Listar]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ---------------------------------------------
-- MÓDULO CHOFERES
-- ---------------------------------------------
CREATE   PROCEDURE [dbo].[sp_Chofer_Listar]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdChofer, Nombre, Apellido, FechaNacimiento, Cedula, Estado FROM dbo.Choferes;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Choferes_Disponibles]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Choferes_Disponibles]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdChofer, Nombre, Apellido FROM dbo.Choferes WHERE Estado = 'Disponible';
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_EditarAutobus]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_EditarAutobus]
    @IdAutobus INT,
    @Marca VARCHAR(50),
    @Modelo VARCHAR(50),
    @Placa VARCHAR(20),
    @Color VARCHAR(30),
    @Año INT
AS
BEGIN
    UPDATE Autobuses 
    SET Marca = @Marca, Modelo = @Modelo, Placa = @Placa, Color = @Color, Anio = @Año
    WHERE IdAutobus = @IdAutobus
END
GO
/****** Object:  StoredProcedure [dbo].[sp_EditarRuta]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_EditarRuta]
    @IdRuta INT,
    @Nombre VARCHAR(100),
    @Estado VARCHAR(50)
AS
BEGIN
    UPDATE Rutas SET Nombre = @Nombre, Estado = @Estado WHERE IdRuta = @IdRuta;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_EliminarAutobus]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_EliminarAutobus]
    @IdAutobus INT
AS
BEGIN
    DELETE FROM Asignaciones WHERE IdAutobus = @IdAutobus;
    DELETE FROM Autobuses WHERE IdAutobus = @IdAutobus;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_EliminarChofer]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_EliminarChofer]
    @IdChofer INT
AS
BEGIN
    DELETE FROM Choferes WHERE IdChofer = @IdChofer
END
GO
/****** Object:  StoredProcedure [dbo].[sp_EliminarRuta]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_EliminarRuta]
    @IdRuta INT
AS
BEGIN
    DELETE FROM Rutas WHERE IdRuta = @IdRuta;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_InsertarAutobus]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[sp_InsertarAutobus]
    @Marca VARCHAR(50),
    @Modelo VARCHAR(50),
    @Placa VARCHAR(20),
    @Color VARCHAR(30),
    @Año INT
AS
BEGIN
    INSERT INTO Autobuses (Marca, Modelo, Placa, Color, Anio)
    VALUES (@Marca, @Modelo, @Placa, @Color, @Año)
END
GO
/****** Object:  StoredProcedure [dbo].[sp_InsertarChofer]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_InsertarChofer]
    @Nombre VARCHAR(50),
    @Apellido VARCHAR(50),
    @FechaNacimiento DATE,
    @Cedula VARCHAR(20)
AS
BEGIN
    INSERT INTO Choferes (Nombre, Apellido, FechaNacimiento, Cedula, Estado)
    VALUES (@Nombre, @Apellido, @FechaNacimiento, @Cedula, 1)
END
GO
/****** Object:  StoredProcedure [dbo].[sp_InsertarRuta]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_InsertarRuta]
    @Nombre VARCHAR(100),
    @Estado VARCHAR(50)
AS
BEGIN
    INSERT INTO Rutas (Nombre, Estado) VALUES (@Nombre, @Estado);
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Login]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_Login]
    @NombreUsuario VARCHAR(50),
    @Clave VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdUsuario, NombreUsuario, Rol
    FROM dbo.Usuarios
    WHERE NombreUsuario = @NombreUsuario AND Clave = @Clave;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_MostrarRutas]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[sp_MostrarRutas]
AS
BEGIN
    SELECT IdRuta, Nombre, Estado FROM Rutas;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Ruta_Actualizar]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Ruta_Actualizar]
    @IdRuta INT,
    @Nombre VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Rutas SET Nombre = @Nombre WHERE IdRuta = @IdRuta;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Ruta_Eliminar]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Ruta_Eliminar]
    @IdRuta INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Rutas WHERE IdRuta = @IdRuta;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Ruta_Insertar]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Ruta_Insertar]
    @Nombre VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Rutas (Nombre) VALUES (@Nombre);
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Ruta_Listar]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ---------------------------------------------
-- MÓDULO RUTAS
-- ---------------------------------------------
CREATE   PROCEDURE [dbo].[sp_Ruta_Listar]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdRuta, Nombre, Estado FROM dbo.Rutas;
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_Rutas_Disponibles]    Script Date: 20/8/2026 8:47:15 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[sp_Rutas_Disponibles]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdRuta, Nombre FROM dbo.Rutas WHERE Estado = 'Disponible';
END;
GO
USE [master]
GO
ALTER DATABASE [SistemaAutobuses] SET  READ_WRITE 
GO
