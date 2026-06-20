USE [master]
GO
CREATE DATABASE [Practica2]
GO
USE [Practica2]

GO
CREATE TABLE [dbo].[Clientes](
	[IdCliente] [bigint] IDENTITY(1,1) NOT NULL,
	[Cedula] [varchar](50) NOT NULL,
	[Nombre] [varchar](100) NOT NULL,
	[Correo] [varchar](100) NOT NULL,
	[Estado] [bit] NOT NULL,
 CONSTRAINT [PK_Clientes] PRIMARY KEY CLUSTERED 
(
	[IdCliente] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Mascotas]    Script Date: 20/6/2026 01:29:26 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Mascotas](
	[IdMascota] [bigint] IDENTITY(1,1) NOT NULL,
	[Nombre] [varchar](100) NOT NULL,
	[Especie] [varchar](100) NOT NULL,
	[Raza] [varchar](100) NOT NULL,
	[Peso] [decimal](8, 2) NOT NULL,
	[IdCliente] [bigint] NOT NULL,
 CONSTRAINT [PK_Mascotas] PRIMARY KEY CLUSTERED 
(
	[IdMascota] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Clientes] ON 
GO
INSERT [dbo].[Clientes] ([IdCliente], [Cedula], [Nombre], [Correo], [Estado]) VALUES (10, N'116700557', N'Fernanda Fajardo', N'ff@gmail.com', 1)
GO
SET IDENTITY_INSERT [dbo].[Clientes] OFF
GO
SET IDENTITY_INSERT [dbo].[Mascotas] ON 
GO
INSERT [dbo].[Mascotas] ([IdMascota], [Nombre], [Especie], [Raza], [Peso], [IdCliente]) VALUES (3, N'Bluey', N'Perro', N'Desconocida', CAST(40.00 AS Decimal(8, 2)), 10)
GO
SET IDENTITY_INSERT [dbo].[Mascotas] OFF
GO
ALTER TABLE [dbo].[Mascotas]  WITH CHECK ADD  CONSTRAINT [FK_Mascotas_Clientes] FOREIGN KEY([IdCliente])
REFERENCES [dbo].[Clientes] ([IdCliente])
GO
ALTER TABLE [dbo].[Mascotas] CHECK CONSTRAINT [FK_Mascotas_Clientes]
GO
CREATE PROCEDURE [dbo].[spConsultarClientes]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        IdCliente,
        Cedula,
        Nombre,
        Correo
    FROM dbo.Clientes
    WHERE Estado = 1
    ORDER BY Nombre;
END

GO
CREATE   PROCEDURE [dbo].[spConsultarMascotas]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        C.Cedula AS CedulaCliente,
        C.Nombre AS NombreCliente,
        M.Nombre AS NombreMascota,
        M.Especie,
        M.Peso
    FROM dbo.Mascotas M
    INNER JOIN dbo.Clientes C
        ON M.IdCliente = C.IdCliente
    ORDER BY C.Nombre, M.Nombre;
END

GO
CREATE PROCEDURE [dbo].[spRegistrarCliente]
    @Cedula VARCHAR(50),
    @Nombre VARCHAR(100),
    @Correo VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Clientes WHERE Cedula = @Cedula)
    BEGIN
        SELECT 0 AS Resultado;
        RETURN;
    END

    INSERT INTO Clientes (Cedula, Nombre, Correo, Estado)
    VALUES (@Cedula, @Nombre, @Correo, 1);

    SELECT 1 AS Resultado;
END

GO
CREATE PROCEDURE [dbo].[spRegistrarMascota]
    @Nombre varchar(100),
    @Especie varchar(100),
    @Raza varchar(100),
    @Peso decimal(8,2),
    @IdCliente bigint
AS
BEGIN
    SET NOCOUNT ON;

    IF (
        SELECT COUNT(1)
        FROM dbo.Mascotas
        WHERE Especie = @Especie
    ) >= 2
    BEGIN
        SELECT 0 AS Resultado;
        RETURN;
    END

    INSERT INTO dbo.Mascotas
    (
        Nombre,
        Especie,
        Raza,
        Peso,
        IdCliente
    )
    VALUES
    (
        @Nombre,
        @Especie,
        @Raza,
        @Peso,
        @IdCliente
    );

    SELECT 1 AS Resultado;
END
GO
USE [master]
GO
ALTER DATABASE [Practica2] SET  READ_WRITE 
GO
