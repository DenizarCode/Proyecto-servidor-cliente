USE [BaseDatosProjecto]
GO
/****** Object:  Table [dbo].[Administrador]    Script Date: 09/02/2026 06:35:08 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Administrador](
	[Identificacion] [numeric](11, 0) NOT NULL,
	[Nombre] [varchar](40) NOT NULL,
	[PrimerApellido] [varchar](40) NOT NULL,
	[SegundoApellido] [varchar](40) NOT NULL,
	[FechaNacimiento] [datetime2](7) NOT NULL,
	[FechaContratacion] [datetime2](7) NOT NULL,
 CONSTRAINT [PK_Administrador] PRIMARY KEY CLUSTERED 
(
	[Identificacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CategoriaVideojuego]    Script Date: 09/02/2026 06:35:08 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CategoriaVideojuego](
	[Id] [numeric](4, 0) IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](40) NOT NULL,
	[Descripcion] [nvarchar](80) NOT NULL,
 CONSTRAINT [PK_CategoriaVideojuego] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Cliente]    Script Date: 09/02/2026 06:35:08 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Cliente](
	[Identificacion] [numeric](11, 0) NOT NULL,
	[Nombre] [nvarchar](40) NOT NULL,
	[PrimerApellido] [nvarchar](40) NOT NULL,
	[SegundoApellido] [nvarchar](40) NOT NULL,
	[FechaNacimiento] [datetime2](7) NOT NULL,
	[JugadorEnLinea] [bit] NOT NULL,
 CONSTRAINT [PK_Cliente] PRIMARY KEY CLUSTERED 
(
	[Identificacion] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Reserva]    Script Date: 09/02/2026 06:35:08 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Reserva](
	[Id] [numeric](11, 0) IDENTITY(1,1) NOT NULL,
	[Id_Tienda] [numeric](4, 0) NOT NULL,
	[Id_Videojuego] [numeric](11, 0) NOT NULL,
	[Id_Cliente] [numeric](11, 0) NOT NULL,
	[FechaReserva] [datetime2](7) NOT NULL,
	[Cantidad] [numeric](4, 0) NOT NULL,
 CONSTRAINT [PK_Reserva] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Tienda]    Script Date: 09/02/2026 06:35:08 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Tienda](
	[Id] [numeric](4, 0) IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](40) NOT NULL,
	[Id_Administrador] [numeric](11, 0) NOT NULL,
	[Direccion] [nvarchar](40) NOT NULL,
	[Telefono] [varchar](12) NOT NULL,
	[Activa] [bit] NOT NULL,
 CONSTRAINT [PK_Tienda] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Videojuego]    Script Date: 09/02/2026 06:35:08 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Videojuego](
	[Id] [numeric](11, 0) IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](40) NOT NULL,
	[Id_CategoriaVideojuego] [numeric](4, 0) NOT NULL,
	[Desarrollador] [nvarchar](80) NOT NULL,
	[Lanzamiento] [numeric](4, 0) NOT NULL,
	[Fisico] [bit] NOT NULL,
 CONSTRAINT [PK_Videojuego] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[VideojuegosXTienda]    Script Date: 09/02/2026 06:35:08 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[VideojuegosXTienda](
	[Id_Tienda] [numeric](4, 0) NOT NULL,
	[Id_Videojuego] [numeric](11, 0) NOT NULL,
	[Existencias] [numeric](4, 0) NOT NULL,
 CONSTRAINT [PK_VideojuegosXTienda] PRIMARY KEY CLUSTERED 
(
	[Id_Tienda] ASC,
	[Id_Videojuego] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Reserva]  WITH CHECK ADD  CONSTRAINT [FK_Reserva_Cliente] FOREIGN KEY([Id_Cliente])
REFERENCES [dbo].[Cliente] ([Identificacion])
GO
ALTER TABLE [dbo].[Reserva] CHECK CONSTRAINT [FK_Reserva_Cliente]
GO
ALTER TABLE [dbo].[Reserva]  WITH CHECK ADD  CONSTRAINT [FK_Reserva_Tienda] FOREIGN KEY([Id_Tienda])
REFERENCES [dbo].[Tienda] ([Id])
GO
ALTER TABLE [dbo].[Reserva] CHECK CONSTRAINT [FK_Reserva_Tienda]
GO
ALTER TABLE [dbo].[Reserva]  WITH CHECK ADD  CONSTRAINT [FK_Reserva_Videojuego] FOREIGN KEY([Id_Videojuego])
REFERENCES [dbo].[Videojuego] ([Id])
GO
ALTER TABLE [dbo].[Reserva] CHECK CONSTRAINT [FK_Reserva_Videojuego]
GO
ALTER TABLE [dbo].[Tienda]  WITH CHECK ADD  CONSTRAINT [FK_Tienda_Administrador] FOREIGN KEY([Id_Administrador])
REFERENCES [dbo].[Administrador] ([Identificacion])
GO
ALTER TABLE [dbo].[Tienda] CHECK CONSTRAINT [FK_Tienda_Administrador]
GO
ALTER TABLE [dbo].[Videojuego]  WITH CHECK ADD  CONSTRAINT [FK_Videojuego_CategoriaVideojuego] FOREIGN KEY([Id_CategoriaVideojuego])
REFERENCES [dbo].[CategoriaVideojuego] ([Id])
GO
ALTER TABLE [dbo].[Videojuego] CHECK CONSTRAINT [FK_Videojuego_CategoriaVideojuego]
GO
ALTER TABLE [dbo].[VideojuegosXTienda]  WITH CHECK ADD  CONSTRAINT [FK_VideojuegosXTienda_Tienda] FOREIGN KEY([Id_Tienda])
REFERENCES [dbo].[Tienda] ([Id])
GO
ALTER TABLE [dbo].[VideojuegosXTienda] CHECK CONSTRAINT [FK_VideojuegosXTienda_Tienda]
GO
ALTER TABLE [dbo].[VideojuegosXTienda]  WITH CHECK ADD  CONSTRAINT [FK_VideojuegosXTienda_Videojuego] FOREIGN KEY([Id_Videojuego])
REFERENCES [dbo].[Videojuego] ([Id])
GO
ALTER TABLE [dbo].[VideojuegosXTienda] CHECK CONSTRAINT [FK_VideojuegosXTienda_Videojuego]
GO
