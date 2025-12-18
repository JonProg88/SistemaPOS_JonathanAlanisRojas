MINI POS – ASP.NET CORE MVC + API
================================

====================================================
REQUISITOS
====================================================
- .NET SDK 8.0
- SQL Server (LocalDB o Express)
- Visual Studio 2022
- Git

====================================================
BASE DE DATOS
====================================================

1) Crear base de datos

CREATE DATABASE MiniPOSDB;
GO

====================================================
TABLAS (EJECUTAR EN ESTE ORDEN)
====================================================

-------------------------------
PRODUCTOS
-------------------------------
USE [MiniPOSDB]
GO

CREATE TABLE [dbo].[Productos](
	[Id] UNIQUEIDENTIFIER NOT NULL,
	[SKU] NVARCHAR(50) NOT NULL,
	[Nombre] NVARCHAR(150) NOT NULL,
	[Precio] DECIMAL(18,2) NOT NULL,
	[Stock] INT NOT NULL,
	[Activo] BIT NOT NULL,
PRIMARY KEY ([Id])
)
GO

ALTER TABLE Productos ADD DEFAULT ((1)) FOR Activo
ALTER TABLE Productos ADD CONSTRAINT CK_Productos_Precio CHECK (Precio > 0)
ALTER TABLE Productos ADD CONSTRAINT CK_Productos_Stock CHECK (Stock >= 0)
CREATE UNIQUE INDEX UX_Productos_SKU ON Productos(SKU)
GO

-------------------------------
VENTAS
-------------------------------
USE [MiniPOSDB]
GO

CREATE TABLE [dbo].[Ventas](
	[Id] UNIQUEIDENTIFIER NOT NULL,
	[Folio] NVARCHAR(50) NOT NULL,
	[Subtotal] DECIMAL(18,2) NOT NULL,
	[Impuestos] DECIMAL(18,2) NOT NULL,
	[Total] DECIMAL(18,2) NOT NULL,
	[Estado] NVARCHAR(20) NOT NULL,
	[Fecha] DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
PRIMARY KEY ([Id])
)
GO

CREATE UNIQUE INDEX UX_Ventas_Folio ON Ventas(Folio)
GO

-------------------------------
VENTA ITEMS
-------------------------------
USE [MiniPOSDB]
GO

CREATE TABLE [dbo].[VentaItems](
	[Id] UNIQUEIDENTIFIER NOT NULL,
	[VentaId] UNIQUEIDENTIFIER NOT NULL,
	[ProductoId] UNIQUEIDENTIFIER NOT NULL,
	[Cantidad] INT NOT NULL,
	[PrecioUnitario] DECIMAL(18,2) NOT NULL,
	[TotalLinea] DECIMAL(18,2) NOT NULL,
PRIMARY KEY ([Id])
)
GO

ALTER TABLE VentaItems ADD CONSTRAINT FK_VentaItems_Ventas 
FOREIGN KEY (VentaId) REFERENCES Ventas(Id)

ALTER TABLE VentaItems ADD CONSTRAINT FK_VentaItems_Productos 
FOREIGN KEY (ProductoId) REFERENCES Productos(Id)

ALTER TABLE VentaItems ADD CONSTRAINT CK_VentaItems_Cantidad CHECK (Cantidad > 0)
GO

-------------------------------
PAGOS
-------------------------------
USE [MiniPOSDB]
GO

CREATE TABLE [dbo].[Pagos](
	[Id] UNIQUEIDENTIFIER NOT NULL,
	[VentaId] UNIQUEIDENTIFIER NOT NULL,
	[Metodo] NVARCHAR(10) NOT NULL,
	[Monto] DECIMAL(18,2) NOT NULL,
	[Reference] NVARCHAR(100),
	[Status] NVARCHAR(20) NOT NULL,
	[AuthCode] NVARCHAR(50),
	[Fecha] DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
PRIMARY KEY ([Id])
)
GO

ALTER TABLE Pagos ADD CONSTRAINT FK_Pagos_Ventas 
FOREIGN KEY (VentaId) REFERENCES Ventas(Id)

ALTER TABLE Pagos ADD CONSTRAINT CK_Pagos_Monto CHECK (Monto > 0)
GO

====================================================
SEED DE PRODUCTOS
====================================================

INSERT INTO Productos (Id, SKU, Nombre, Precio, Stock, Activo)
VALUES
(NEWID(),'SKU-001','Coca Cola 600ml',18,50,1),
(NEWID(),'SKU-002','Sabritas Original',20,40,1),
(NEWID(),'SKU-003','Galletas Oreo',15.50,30,1)

====================================================
CONFIGURAR API
====================================================


====================================================
CÓMO EJECUTAR EL PROYECTO
====================================================

1) Requisitos
----------------
- .NET SDK 8.0
- SQL Server (LocalDB o Express)
- Visual Studio 2022
- Git

2) Clonar repositorio
----------------
git clone https://github.com/JonProg88/SistemaPOS_JonathanAlanizRojas.git
cd SistemaPOS_JonathanAlanizRojas

====================================================
CONFIGURAR CONNECTION STRING
====================================================

Archivo:
POS_API_Front_MVC/appsettings.json

Modificar la cadena de conexión según tu SQL Server:

"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=MiniPOSDB;Trusted_Connection=True;TrustServerCertificate=True;"
}

====================================================
MIGRATIONS (EF CORE)
====================================================

Desde la carpeta del proyecto API:

cd POS_API_Front_MVC

1) Restaurar paquetes
dotnet restore

2) Aplicar migraciones
dotnet ef database update

Esto crea automáticamente todas las tablas:
- Productos
- Ventas
- VentaItems
- Pagos

====================================================
EJECUTAR LA API
====================================================

Desde POS_API_Front_MVC:

dotnet run

Swagger:
https://localhost:5037/swagger

Aquí se pueden probar TODOS los endpoints:
- Productos
- Ventas
- Pagos

====================================================
EJECUTAR EL FRONTEND (MVC)
====================================================

Desde POS_Web_MVC:

dotnet run

URLs principales:
- Productos (CRUD): https://localhost:5195/Productos
- POS:              https://localhost:5195/Pos

====================================================
CÓMO PROBAR EL SISTEMA (FLUJO)
====================================================

1) Abrir Swagger
- https://localhost:5037/swagger

2) Crear productos (si no hay datos)
- POST /api/productos

3) Ir al Front:
- /Productos → Alta / Edición / Eliminación
- /Pos → Buscar productos, agregar al carrito y cobrar

====================================================
SEED DE DATOS (CARGA RÁPIDA)
====================================================

Opción A – EF Core (al ejecutar migrations)
-------------------------------------------
El proyecto incluye datos iniciales mediante código (seed).

Opción B – SQL Manual
---------------------
Ejecutar el siguiente script:

INSERT INTO Productos (Id, SKU, Nombre, Precio, Stock, Activo)
VALUES
(NEWID(),'SKU-001','Coca Cola 600ml',18,50,1),
(NEWID(),'SKU-002','Sabritas Original',20,40,1),
(NEWID(),'SKU-003','Galletas Oreo',15.50,30,1)

====================================================
FUNCIONALIDADES IMPLEMENTADAS
====================================================

POS
- Buscador de productos
- Carrito (sumar, quitar)
- Resumen de totales
- Modal de cobro
- Pago efectivo / tarjeta (simulado)
- Spinner y alertas

Productos
- Lista con búsqueda
- Alta / Edición (modal)
- Eliminación con confirmación

UI
- Bootstrap
- Bootstrap Icons
- Responsive

====================================================
FIN
====================================================












