USE [master]
GO
/****** Object:  Database [ShippingInvoices]    Script Date: 18-12-2026 01:26:49 ******/
CREATE DATABASE [ShippingInvoices]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'ShippingOrders', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL14.SQLEXPRESS\MSSQL\DATA\ShippingOrders.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'ShippingOrders_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL14.SQLEXPRESS\MSSQL\DATA\ShippingOrders_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
GO
ALTER DATABASE [ShippingInvoices] SET COMPATIBILITY_LEVEL = 140
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [ShippingInvoices].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [ShippingInvoices] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [ShippingInvoices] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [ShippingInvoices] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [ShippingInvoices] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [ShippingInvoices] SET ARITHABORT OFF 
GO
ALTER DATABASE [ShippingInvoices] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [ShippingInvoices] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [ShippingInvoices] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [ShippingInvoices] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [ShippingInvoices] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [ShippingInvoices] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [ShippingInvoices] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [ShippingInvoices] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [ShippingInvoices] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [ShippingInvoices] SET  DISABLE_BROKER 
GO
ALTER DATABASE [ShippingInvoices] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [ShippingInvoices] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [ShippingInvoices] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [ShippingInvoices] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [ShippingInvoices] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [ShippingInvoices] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [ShippingInvoices] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [ShippingInvoices] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [ShippingInvoices] SET  MULTI_USER 
GO
ALTER DATABASE [ShippingInvoices] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [ShippingInvoices] SET DB_CHAINING OFF 
GO
ALTER DATABASE [ShippingInvoices] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [ShippingInvoices] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [ShippingInvoices] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [ShippingInvoices] SET QUERY_STORE = OFF
GO
USE [ShippingInvoices]
GO
/****** Object:  Table [dbo].[Clients]    Script Date: 18-12-2026 01:26:49 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Clients](
	[ClientId] [int] IDENTITY(1,1) NOT NULL,
	[OperatingName] [nvarchar](300) NOT NULL,
	[Address] [nvarchar](500) NOT NULL,
	[Mobile] [nchar](12) NULL,
	[CompanyId] [int] NULL,
	[Email] [nvarchar](80) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[AddedOn] [datetime] NULL,
	[UpdatedOn] [datetime] NULL,
	[RowVersion] [timestamp] NOT NULL,
 CONSTRAINT [PK_Clients] PRIMARY KEY CLUSTERED 
(
	[ClientId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Company]    Script Date: 18-12-2026 01:26:49 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Company](
	[CompanyId] [int] IDENTITY(1,1) NOT NULL,
	[CompanyName] [nvarchar](250) NOT NULL,
	[Email] [nvarchar](150) NOT NULL,
	[Mobile] [nchar](15) NULL,
	[Address] [nvarchar](300) NULL,
	[PostalCode] [nchar](10) NULL,
	[OperatingCurrency] [nchar](50) NOT NULL,
	[AddedOn] [datetime] NULL,
	[UpdatedOn] [datetime] NULL,
 CONSTRAINT [PK_Company] PRIMARY KEY CLUSTERED 
(
	[CompanyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Invoices]    Script Date: 18-12-2026 01:26:49 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Invoices](
	[InvoiceId] [int] IDENTITY(1,1) NOT NULL,
	[ClientId] [int] NOT NULL,
	[OrderId] [int] NOT NULL,
	[InvoiceNumber] [nvarchar](80) NOT NULL,
	[Amount] [decimal](15, 2) NOT NULL,
	[Taxes] [decimal](12, 2) NOT NULL,
	[ShippingCost] [decimal](12, 2) NOT NULL,
	[PaymentMode] [nvarchar](100) NULL,
	[Status] [nvarchar](50) NULL,
	[InvoiceDate] [datetime] NULL,
	[UpdateOn] [datetime] NULL,
	[RowVersion] [timestamp] NOT NULL,
 CONSTRAINT [PK_Invoices] PRIMARY KEY CLUSTERED 
(
	[InvoiceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OrderItem]    Script Date: 18-12-2026 01:26:49 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderItem](
	[OrderItemId] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[ProductId] [int] NOT NULL,
	[ProductName] [nvarchar](150) NOT NULL,
	[Price] [decimal](12, 2) NULL,
	[Quantity] [int] NOT NULL,
	[AddedOn] [datetime] NULL,
	[UpdatedOn] [datetime] NULL,
	[RowVersion] [timestamp] NOT NULL,
 CONSTRAINT [PK_OrderItem] PRIMARY KEY CLUSTERED 
(
	[OrderItemId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Products]    Script Date: 18-12-2026 01:26:49 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Products](
	[ProductId] [int] IDENTITY(1,1) NOT NULL,
	[ProductName] [nvarchar](150) NOT NULL,
	[ProductCategory] [nvarchar](100) NULL,
	[Price] [decimal](12, 2) NOT NULL,
	[MinQty] [int] NOT NULL,
	[MaxQty] [int] NOT NULL,
	[AddedOn] [datetime] NULL,
	[UpdatedOn] [datetime] NULL,
	[RowVersion] [timestamp] NOT NULL,
 CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED 
(
	[ProductId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PurchaseOrder]    Script Date: 18-12-2026 01:26:49 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PurchaseOrder](
	[OrderId] [int] IDENTITY(1,1) NOT NULL,
	[ClientId] [int] NOT NULL,
	[OrderAmount] [decimal](15, 2) NOT NULL,
	[Taxes] [decimal](10, 2) NOT NULL,
	[OrderDate] [datetime] NOT NULL,
	[RowVersion] [timestamp] NOT NULL,
 CONSTRAINT [PK_PurchaseOrder] PRIMARY KEY CLUSTERED 
(
	[OrderId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 18-12-2026 01:26:49 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[UserId] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](150) NOT NULL,
	[Email] [nvarchar](100) NOT NULL,
	[Password] [nvarchar](100) NOT NULL,
	[CompanyId] [int] NULL,
	[Role] [nvarchar](30) NOT NULL,
	[AddedOn] [datetime] NULL,
	[UpdatedOn] [datetime] NULL,
 CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Clients] ON 
GO
INSERT [dbo].[Clients] ([ClientId], [OperatingName], [Address], [Mobile], [CompanyId], [Email], [IsActive], [AddedOn], [UpdatedOn]) VALUES (1, N'Apollo Traders', N'D-105-109 Queen Street Park', N'854125012   ', 1, N'sales@apollotraders.com', 1, CAST(N'2026-12-05T22:04:01.657' AS DateTime), NULL)
GO
INSERT [dbo].[Clients] ([ClientId], [OperatingName], [Address], [Mobile], [CompanyId], [Email], [IsActive], [AddedOn], [UpdatedOn]) VALUES (2, N'Xin Quan Enterprise', N'Great Wall Road, Main Street', N'874512012   ', 2, N'sales@xinquan.com', 1, CAST(N'2026-12-05T22:05:56.370' AS DateTime), NULL)
GO
INSERT [dbo].[Clients] ([ClientId], [OperatingName], [Address], [Mobile], [CompanyId], [Email], [IsActive], [AddedOn], [UpdatedOn]) VALUES (3, N'Adani Enterprise', N'Adani Park, stadium road', N'985625410   ', 1, N'sales@adaniEnterprise.com', 1, CAST(N'2026-12-05T22:07:14.180' AS DateTime), NULL)
GO
INSERT [dbo].[Clients] ([ClientId], [OperatingName], [Address], [Mobile], [CompanyId], [Email], [IsActive], [AddedOn], [UpdatedOn]) VALUES (4, N'Vedanta Enterprise', N'Queen Elizabeth street, near clown jewels hotel', N'741258630   ', 2, N'sales@vedantaenterprise.com', 1, CAST(N'2026-12-05T22:09:02.970' AS DateTime), NULL)
GO
SET IDENTITY_INSERT [dbo].[Clients] OFF
GO
SET IDENTITY_INSERT [dbo].[Company] ON 
GO
INSERT [dbo].[Company] ([CompanyId], [CompanyName], [Email], [Mobile], [Address], [PostalCode], [OperatingCurrency], [AddedOn], [UpdatedOn]) VALUES (1, N'Apollo Transportation', N'sales@apollo.com', N'+123 7412589630', NULL, NULL, N'INR                                               ', CAST(N'2026-12-16T21:54:16.777' AS DateTime), NULL)
GO
INSERT [dbo].[Company] ([CompanyId], [CompanyName], [Email], [Mobile], [Address], [PostalCode], [OperatingCurrency], [AddedOn], [UpdatedOn]) VALUES (2, N'DHL Shippers', N'sales@dhlshippers.com', N'+44 74125741   ', NULL, NULL, N'GBP                                               ', CAST(N'2026-12-16T21:55:18.963' AS DateTime), NULL)
GO
INSERT [dbo].[Company] ([CompanyId], [CompanyName], [Email], [Mobile], [Address], [PostalCode], [OperatingCurrency], [AddedOn], [UpdatedOn]) VALUES (3, N'UPS Shippers', N'sales@upsshippers.com', N'+41 72324741   ', NULL, NULL, N'EUR                                               ', CAST(N'2026-12-16T21:56:00.820' AS DateTime), NULL)
GO
INSERT [dbo].[Company] ([CompanyId], [CompanyName], [Email], [Mobile], [Address], [PostalCode], [OperatingCurrency], [AddedOn], [UpdatedOn]) VALUES (4, N'Abraham Transport and Shippers', N'sales@abraham.com', N'+1 854120256   ', NULL, NULL, N'USD                                               ', CAST(N'2026-12-16T21:57:41.880' AS DateTime), NULL)
GO
SET IDENTITY_INSERT [dbo].[Company] OFF
GO
SET IDENTITY_INSERT [dbo].[Invoices] ON 
GO
INSERT [dbo].[Invoices] ([InvoiceId], [ClientId], [OrderId], [InvoiceNumber], [Amount], [Taxes], [ShippingCost], [PaymentMode], [Status], [InvoiceDate], [UpdateOn]) VALUES (1, 1, 1, N'INV-20261205-473bf9cf89e94db798f3936d43af08ea', CAST(125000.00 AS Decimal(15, 2)), CAST(2500.00 AS Decimal(12, 2)), CAST(1000.00 AS Decimal(12, 2)), N'CASH', N'Pending', CAST(N'2026-12-05T22:39:34.613' AS DateTime), NULL)
GO
INSERT [dbo].[Invoices] ([InvoiceId], [ClientId], [OrderId], [InvoiceNumber], [Amount], [Taxes], [ShippingCost], [PaymentMode], [Status], [InvoiceDate], [UpdateOn]) VALUES (2, 2, 2, N'INV-20261205-37df6561f5694479804f706c78eb1797', CAST(135000.00 AS Decimal(15, 2)), CAST(2560.00 AS Decimal(12, 2)), CAST(1100.00 AS Decimal(12, 2)), N'CHEQUE', N'Submitted', CAST(N'2026-12-05T22:39:34.613' AS DateTime), NULL)
GO
INSERT [dbo].[Invoices] ([InvoiceId], [ClientId], [OrderId], [InvoiceNumber], [Amount], [Taxes], [ShippingCost], [PaymentMode], [Status], [InvoiceDate], [UpdateOn]) VALUES (3, 3, 3, N'INV-20261205-6e0f42a0dbcf4a80b67897c3345a9cff', CAST(2050000.00 AS Decimal(15, 2)), CAST(20500.00 AS Decimal(12, 2)), CAST(1200.00 AS Decimal(12, 2)), N'SWIFT - Bank Transfer', N'Confirmed', CAST(N'2026-12-05T22:39:34.613' AS DateTime), NULL)
GO
INSERT [dbo].[Invoices] ([InvoiceId], [ClientId], [OrderId], [InvoiceNumber], [Amount], [Taxes], [ShippingCost], [PaymentMode], [Status], [InvoiceDate], [UpdateOn]) VALUES (4, 4, 4, N'INV-20261205-8cb40009864a4646ba7dbdee313a5561', CAST(250000.00 AS Decimal(15, 2)), CAST(125.50 AS Decimal(12, 2)), CAST(1000.00 AS Decimal(12, 2)), N'UPI', N'Confirmed', CAST(N'2026-12-05T22:39:34.613' AS DateTime), NULL)
GO
INSERT [dbo].[Invoices] ([InvoiceId], [ClientId], [OrderId], [InvoiceNumber], [Amount], [Taxes], [ShippingCost], [PaymentMode], [Status], [InvoiceDate], [UpdateOn]) VALUES (5, 1, 5, N'INV-20261205-3d04b1c4a6db417b894a68d5ea8c03ec', CAST(2050000.00 AS Decimal(15, 2)), CAST(20500.00 AS Decimal(12, 2)), CAST(1500.00 AS Decimal(12, 2)), NULL, N'Pending', CAST(N'2026-12-05T22:39:34.613' AS DateTime), NULL)
GO
INSERT [dbo].[Invoices] ([InvoiceId], [ClientId], [OrderId], [InvoiceNumber], [Amount], [Taxes], [ShippingCost], [PaymentMode], [Status], [InvoiceDate], [UpdateOn]) VALUES (6, 1, 12, N'INV-20261205-af91efbdae614c12b0cace6950fa5c03', CAST(145000.00 AS Decimal(15, 2)), CAST(1458.25 AS Decimal(12, 2)), CAST(700.00 AS Decimal(12, 2)), N'Swift', N'Completed', CAST(N'2026-12-05T22:39:34.613' AS DateTime), NULL)
GO
INSERT [dbo].[Invoices] ([InvoiceId], [ClientId], [OrderId], [InvoiceNumber], [Amount], [Taxes], [ShippingCost], [PaymentMode], [Status], [InvoiceDate], [UpdateOn]) VALUES (7, 3, 13, N'INV-20261205-a42e7e565c0d4ce4a5a713115367dcd2', CAST(400000.00 AS Decimal(15, 2)), CAST(1458.71 AS Decimal(12, 2)), CAST(900.00 AS Decimal(12, 2)), N'Swift', N'In-Transit', CAST(N'2026-12-05T22:39:34.613' AS DateTime), NULL)
GO
INSERT [dbo].[Invoices] ([InvoiceId], [ClientId], [OrderId], [InvoiceNumber], [Amount], [Taxes], [ShippingCost], [PaymentMode], [Status], [InvoiceDate], [UpdateOn]) VALUES (8, 4, 14, N'INV-20261205-2399f2d8ffda4fe482d241339a626f86', CAST(450000.00 AS Decimal(15, 2)), CAST(751.14 AS Decimal(12, 2)), CAST(950.00 AS Decimal(12, 2)), N'CHEQUE', N'Completed', CAST(N'2026-12-05T22:39:34.613' AS DateTime), NULL)
GO
INSERT [dbo].[Invoices] ([InvoiceId], [ClientId], [OrderId], [InvoiceNumber], [Amount], [Taxes], [ShippingCost], [PaymentMode], [Status], [InvoiceDate], [UpdateOn]) VALUES (9, 2, 15, N'INV-20261205-00c4d85ed2ad4c8ab87372c53e81dde1', CAST(1200000.00 AS Decimal(15, 2)), CAST(952.10 AS Decimal(12, 2)), CAST(1950.00 AS Decimal(12, 2)), N'CASH', N'In-Transit', CAST(N'2026-12-05T22:39:34.613' AS DateTime), NULL)
GO
INSERT [dbo].[Invoices] ([InvoiceId], [ClientId], [OrderId], [InvoiceNumber], [Amount], [Taxes], [ShippingCost], [PaymentMode], [Status], [InvoiceDate], [UpdateOn]) VALUES (10, 1, 16, N'INV-20261205-3b8f5cf908294fe09348930e7b670ae2', CAST(850000.00 AS Decimal(15, 2)), CAST(452.36 AS Decimal(12, 2)), CAST(1450.00 AS Decimal(12, 2)), N'CASH', N'Completed', CAST(N'2026-12-05T22:39:34.613' AS DateTime), NULL)
GO
INSERT [dbo].[Invoices] ([InvoiceId], [ClientId], [OrderId], [InvoiceNumber], [Amount], [Taxes], [ShippingCost], [PaymentMode], [Status], [InvoiceDate], [UpdateOn]) VALUES (11, 3, 17, N'INV-20261205-40c6104f18774550ad68fdf26eee14a7', CAST(750000.00 AS Decimal(15, 2)), CAST(352.36 AS Decimal(12, 2)), CAST(1150.00 AS Decimal(12, 2)), N'SWIFT-Bank Transfer', N'In-Transit', NULL, CAST(N'2026-12-05T23:04:50.900' AS DateTime))
GO
SET IDENTITY_INSERT [dbo].[Invoices] OFF
GO
SET IDENTITY_INSERT [dbo].[Products] ON 
GO
INSERT [dbo].[Products] ([ProductId], [ProductName], [ProductCategory], [Price], [MinQty], [MaxQty], [AddedOn], [UpdatedOn]) VALUES (1, N'MRI Machine', N'Heavy Machines', CAST(1500000.00 AS Decimal(12, 2)), 10, 25, CAST(N'2026-12-05T19:55:11.107' AS DateTime), NULL)
GO
INSERT [dbo].[Products] ([ProductId], [ProductName], [ProductCategory], [Price], [MinQty], [MaxQty], [AddedOn], [UpdatedOn]) VALUES (2, N'CT Scan Machine', N'Heavy Machines', CAST(850000.00 AS Decimal(12, 2)), 5, 10, CAST(N'2026-12-05T19:56:30.237' AS DateTime), NULL)
GO
INSERT [dbo].[Products] ([ProductId], [ProductName], [ProductCategory], [Price], [MinQty], [MaxQty], [AddedOn], [UpdatedOn]) VALUES (3, N'RO Water Purifier', N'Machines', CAST(1000.00 AS Decimal(12, 2)), 50, 200, CAST(N'2026-12-05T19:59:31.390' AS DateTime), NULL)
GO
INSERT [dbo].[Products] ([ProductId], [ProductName], [ProductCategory], [Price], [MinQty], [MaxQty], [AddedOn], [UpdatedOn]) VALUES (4, N'Copper Sheets', N'Raw Material', CAST(650.00 AS Decimal(12, 2)), 100, 1000, CAST(N'2026-12-05T20:00:51.770' AS DateTime), NULL)
GO
INSERT [dbo].[Products] ([ProductId], [ProductName], [ProductCategory], [Price], [MinQty], [MaxQty], [AddedOn], [UpdatedOn]) VALUES (5, N'IC Chips', N'Electronics', CAST(650.00 AS Decimal(12, 2)), 1000, 10000, CAST(N'2026-12-05T20:02:00.453' AS DateTime), NULL)
GO
INSERT [dbo].[Products] ([ProductId], [ProductName], [ProductCategory], [Price], [MinQty], [MaxQty], [AddedOn], [UpdatedOn]) VALUES (6, N'Dummy CCTV Cameras', N'Electronics', CAST(100.00 AS Decimal(12, 2)), 1000, 10000, CAST(N'2026-12-05T20:03:32.890' AS DateTime), NULL)
GO
INSERT [dbo].[Products] ([ProductId], [ProductName], [ProductCategory], [Price], [MinQty], [MaxQty], [AddedOn], [UpdatedOn]) VALUES (7, N'OLED Screen 45 Inch', N'Electronics', CAST(9000.00 AS Decimal(12, 2)), 500, 10000, CAST(N'2026-12-05T20:04:28.577' AS DateTime), NULL)
GO
INSERT [dbo].[Products] ([ProductId], [ProductName], [ProductCategory], [Price], [MinQty], [MaxQty], [AddedOn], [UpdatedOn]) VALUES (8, N'Surgical Equipments', N'Equipment', CAST(500.00 AS Decimal(12, 2)), 10, 100, CAST(N'2026-12-05T20:09:22.963' AS DateTime), NULL)
GO
SET IDENTITY_INSERT [dbo].[Products] OFF
GO
SET IDENTITY_INSERT [dbo].[PurchaseOrder] ON 
GO
INSERT [dbo].[PurchaseOrder] ([OrderId], [ClientId], [OrderAmount], [Taxes], [OrderDate]) VALUES (1, 1, CAST(125000.00 AS Decimal(15, 2)), CAST(2500.00 AS Decimal(10, 2)), CAST(N'2026-12-05T22:12:38.033' AS DateTime))
GO
INSERT [dbo].[PurchaseOrder] ([OrderId], [ClientId], [OrderAmount], [Taxes], [OrderDate]) VALUES (2, 2, CAST(135000.00 AS Decimal(15, 2)), CAST(2560.00 AS Decimal(10, 2)), CAST(N'2026-12-05T22:12:38.033' AS DateTime))
GO
INSERT [dbo].[PurchaseOrder] ([OrderId], [ClientId], [OrderAmount], [Taxes], [OrderDate]) VALUES (3, 3, CAST(2050000.00 AS Decimal(15, 2)), CAST(20500.00 AS Decimal(10, 2)), CAST(N'2026-12-05T22:12:38.033' AS DateTime))
GO
INSERT [dbo].[PurchaseOrder] ([OrderId], [ClientId], [OrderAmount], [Taxes], [OrderDate]) VALUES (4, 4, CAST(250000.00 AS Decimal(15, 2)), CAST(125.50 AS Decimal(10, 2)), CAST(N'2026-12-05T22:26:28.303' AS DateTime))
GO
INSERT [dbo].[PurchaseOrder] ([OrderId], [ClientId], [OrderAmount], [Taxes], [OrderDate]) VALUES (5, 1, CAST(2050000.00 AS Decimal(15, 2)), CAST(20500.00 AS Decimal(10, 2)), CAST(N'2026-12-05T22:12:38.033' AS DateTime))
GO
INSERT [dbo].[PurchaseOrder] ([OrderId], [ClientId], [OrderAmount], [Taxes], [OrderDate]) VALUES (12, 1, CAST(145000.00 AS Decimal(15, 2)), CAST(1458.25 AS Decimal(10, 2)), CAST(N'2026-12-06T22:12:38.037' AS DateTime))
GO
INSERT [dbo].[PurchaseOrder] ([OrderId], [ClientId], [OrderAmount], [Taxes], [OrderDate]) VALUES (13, 3, CAST(400000.00 AS Decimal(15, 2)), CAST(1458.71 AS Decimal(10, 2)), CAST(N'2026-12-06T22:12:38.077' AS DateTime))
GO
INSERT [dbo].[PurchaseOrder] ([OrderId], [ClientId], [OrderAmount], [Taxes], [OrderDate]) VALUES (14, 4, CAST(450000.00 AS Decimal(15, 2)), CAST(751.14 AS Decimal(10, 2)), CAST(N'2026-12-06T22:12:38.850' AS DateTime))
GO
INSERT [dbo].[PurchaseOrder] ([OrderId], [ClientId], [OrderAmount], [Taxes], [OrderDate]) VALUES (15, 2, CAST(1200000.00 AS Decimal(15, 2)), CAST(952.10 AS Decimal(10, 2)), CAST(N'2026-12-06T22:12:38.850' AS DateTime))
GO
INSERT [dbo].[PurchaseOrder] ([OrderId], [ClientId], [OrderAmount], [Taxes], [OrderDate]) VALUES (16, 1, CAST(850000.00 AS Decimal(15, 2)), CAST(452.36 AS Decimal(10, 2)), CAST(N'2026-12-06T22:12:38.850' AS DateTime))
GO
INSERT [dbo].[PurchaseOrder] ([OrderId], [ClientId], [OrderAmount], [Taxes], [OrderDate]) VALUES (17, 3, CAST(750000.00 AS Decimal(15, 2)), CAST(352.36 AS Decimal(10, 2)), CAST(N'2026-12-06T22:12:38.850' AS DateTime))
GO
SET IDENTITY_INSERT [dbo].[PurchaseOrder] OFF
GO
SET IDENTITY_INSERT [dbo].[Users] ON 
GO
INSERT [dbo].[Users] ([UserId], [Name], [Email], [Password], [CompanyId], [Role], [AddedOn], [UpdatedOn]) VALUES (1, N'Toni Kross', N'tonikross@rmfc.com', N'AQAAAAIAAYagAAAAEMykNTjllYyX4lPyM6Ot9zgVhsKMNyAbbbLwlNYlg9cFGXBj2heErdtKWvQp6qUDFQ==', NULL, N'Super Admin', CAST(N'2026-12-16T21:49:44.117' AS DateTime), CAST(N'2026-12-16T20:11:55.933' AS DateTime))
GO
INSERT [dbo].[Users] ([UserId], [Name], [Email], [Password], [CompanyId], [Role], [AddedOn], [UpdatedOn]) VALUES (2, N'Carlos Puyol', N'carlospuyol@barca.com', N'Admin@123', NULL, N'Super Admin', CAST(N'2026-12-16T21:50:34.050' AS DateTime), NULL)
GO
INSERT [dbo].[Users] ([UserId], [Name], [Email], [Password], [CompanyId], [Role], [AddedOn], [UpdatedOn]) VALUES (3, N'Roberto Carlos', N'robertocarlos@rmfc.com', N'AQAAAAIAAYagAAAAEIPdqVUoGhPiA2WNL/lLebpUKCJhkjuvINtYWX2FUVsG4ov22ETxFteq9TkgL+MaSQ==', 1, N'Admin', CAST(N'2026-12-16T22:00:42.527' AS DateTime), CAST(N'2026-12-17T17:23:48.090' AS DateTime))
GO
INSERT [dbo].[Users] ([UserId], [Name], [Email], [Password], [CompanyId], [Role], [AddedOn], [UpdatedOn]) VALUES (4, N'Kevin Bruyne', N'kevinbruyne@mcfc.com', N'Admin@123', 2, N'Admin', CAST(N'2026-12-16T22:02:10.920' AS DateTime), NULL)
GO
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
ALTER TABLE [dbo].[Clients] ADD  CONSTRAINT [DF_Clients_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Clients]  WITH CHECK ADD  CONSTRAINT [FK_Clients_Company] FOREIGN KEY([CompanyId])
REFERENCES [dbo].[Company] ([CompanyId])
GO
ALTER TABLE [dbo].[Clients] CHECK CONSTRAINT [FK_Clients_Company]
GO
ALTER TABLE [dbo].[Invoices]  WITH CHECK ADD  CONSTRAINT [FK_Invoices_Clients] FOREIGN KEY([ClientId])
REFERENCES [dbo].[Clients] ([ClientId])
GO
ALTER TABLE [dbo].[Invoices] CHECK CONSTRAINT [FK_Invoices_Clients]
GO
ALTER TABLE [dbo].[Invoices]  WITH CHECK ADD  CONSTRAINT [FK_Invoices_PurchaseOrder] FOREIGN KEY([OrderId])
REFERENCES [dbo].[PurchaseOrder] ([OrderId])
GO
ALTER TABLE [dbo].[Invoices] CHECK CONSTRAINT [FK_Invoices_PurchaseOrder]
GO
ALTER TABLE [dbo].[OrderItem]  WITH CHECK ADD  CONSTRAINT [FK_OrderItem_Products] FOREIGN KEY([ProductId])
REFERENCES [dbo].[Products] ([ProductId])
GO
ALTER TABLE [dbo].[OrderItem] CHECK CONSTRAINT [FK_OrderItem_Products]
GO
ALTER TABLE [dbo].[OrderItem]  WITH CHECK ADD  CONSTRAINT [FK_OrderItem_PurchaseOrder] FOREIGN KEY([OrderId])
REFERENCES [dbo].[PurchaseOrder] ([OrderId])
GO
ALTER TABLE [dbo].[OrderItem] CHECK CONSTRAINT [FK_OrderItem_PurchaseOrder]
GO
ALTER TABLE [dbo].[PurchaseOrder]  WITH CHECK ADD  CONSTRAINT [FK_PurchaseOrder_Clients] FOREIGN KEY([ClientId])
REFERENCES [dbo].[Clients] ([ClientId])
GO
ALTER TABLE [dbo].[PurchaseOrder] CHECK CONSTRAINT [FK_PurchaseOrder_Clients]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [FK_Users_Company] FOREIGN KEY([CompanyId])
REFERENCES [dbo].[Company] ([CompanyId])
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [FK_Users_Company]
GO
USE [master]
GO
ALTER DATABASE [ShippingInvoices] SET  READ_WRITE 
GO
