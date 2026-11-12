CREATE DATABASE GimnasioDB;
USE GimnasioDB;

CREATE TABLE Usuarios (
	IdUsuario INT auto_increment PRIMARY KEY,
    NombreUsuario VARCHAR (50) NOT NULL UNIQUE,
    Contrasena VARCHAR(64) NOT NULL,
    Rol VARCHAR (20) NOT NULL CHECK (Rol IN ('Admin', 'Recepcionista'))
    );
    
CREATE TABLE Planes (
	IdPlan INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR (50) NOT NULL,
    Precio DECIMAL (10,2) NOT NULL,
    DuracionDias INT NOT NULL
    );

CREATE TABLE Socios (
	IdSocio INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL,
    Apellido VARCHAR(50) NOT NULL,
    DNI VARCHAR (10) NOT NULL UNIQUE,
    Telefono VARCHAR (20),
    IdPlan INT NOT NULL,
    FechaVencimiento DATE,
    FOREIGN KEY (IdPlan) REFERENCES Planes (IdPlan)
    );
 
CREATE TABLE Pagos (
	IdPago INT AUTO_INCREMENT PRIMARY KEY,
    IdSocio INT NOT NULL,
    Monto DECIMAL (10,2) NOT NULL,
    Fecha DATE NOT NULL,
    FOREIGN KEY (IdSocio) REFERENCES Socios(IdSocio)
    );
    
CREATE TABLE Ingresos (
	IdIngreso INT AUTO_INCREMENT PRIMARY KEY,
    IdSocio INT NOT NULL, 
    FechaHora DATETIME NOT NULL,
    FOREIGN KEY (IdSocio) REFERENCES Socios(IdSocio)
    );
    

INSERT INTO Usuarios (NombreUsuario, Contrasena, Rol) VALUES
('admin',     SHA2('admin123', 256),     'Admin'),
('recepcion', SHA2('recepcion123', 256), 'Recepcionista');

INSERT INTO Planes (Nombre, Precio, DuracionDias) VALUES
('Mensual',    25000, 30),
('Trimestral', 65000, 90);

-- ============================================
-- Aplicación web para socios
-- ============================================

CREATE TABLE CuentasWeb (
  IdCuenta INT AUTO_INCREMENT PRIMARY KEY,
  IdSocio INT NOT NULL UNIQUE,
  Email VARCHAR(100) NOT NULL UNIQUE,
  PasswordHash VARCHAR(100) NOT NULL,
  Estado VARCHAR(20) NOT NULL DEFAULT 'Activa' CHECK (Estado IN ('Activa', 'Suspendida')),
  FechaCreacion DATETIME NOT NULL,
  UltimoLogin DATETIME NULL,
  FOREIGN KEY (IdSocio) REFERENCES Socios(IdSocio) ON DELETE CASCADE
);

CREATE TABLE CodigosActivacion (
  IdCodigo INT AUTO_INCREMENT PRIMARY KEY,
  IdSocio INT NOT NULL,
  CodigoHash CHAR(64) NOT NULL,
  Expira DATETIME NOT NULL,
  UsadoEn DATETIME NULL,
  FOREIGN KEY (IdSocio) REFERENCES Socios(IdSocio) ON DELETE CASCADE
);