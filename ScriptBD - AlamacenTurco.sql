CREATE DATABASE AlmacenTurco;
GO
USE AlmacenTurco;
GO

-- Tabla para el control de acceso vía API
CREATE TABLE Usuarios (
    IdUsuario INT PRIMARY KEY IDENTITY,
    Usuario NVARCHAR(50) NOT NULL,
    Clave NVARCHAR(50) NOT NULL,
    Rol NVARCHAR(20) NOT NULL 
);

-- Tablas de negocio
CREATE TABLE Clientes (
    Identificacion NVARCHAR(20) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL
);

CREATE TABLE Articulos (
    Codigo NVARCHAR(20) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(18,2) NOT NULL,
    Stock INT NOT NULL
);

-- Tablas para Facturación
CREATE TABLE Facturas (
    IdFactura INT PRIMARY KEY IDENTITY,
    Fecha DATETIME DEFAULT GETDATE(),
    IdentificacionCliente NVARCHAR(20) FOREIGN KEY REFERENCES Clientes(Identificacion),
    Total DECIMAL(18,2) NOT NULL
);

CREATE TABLE DetalleFacturas (
    IdDetalle INT PRIMARY KEY IDENTITY,
    IdFactura INT FOREIGN KEY REFERENCES Facturas(IdFactura),
    CodigoArticulo NVARCHAR(20) FOREIGN KEY REFERENCES Articulos(Codigo),
    Cantidad INT NOT NULL,
    Subtotal DECIMAL(18,2) NOT NULL
);

-- Insertar un usuario de prueba
INSERT INTO Usuarios (Usuario, Clave, Rol) VALUES ('admin', '1234', 'Administrador');