SET AUTOCOMMIT=0;
START TRANSACTION;

DROP DATABASE IF EXISTS 5to_Calzados;

CREATE DATABASE 5to_Calzados;

USE 5to_Calzados;

CREATE TABLE Cliente(
    idCliente int PRIMARY KEY AUTO_INCREMENT,
    dni int NOT NULL UNIQUE,
    nombre varchar(45) NOT NULL,
    apellido varchar(45) NOT NULL,
    nacimiento DATE NOT NULL,
    correo varchar(45) NOT NULL
);

CREATE TABLE Color(
    idColor int PRIMARY KEY AUTO_INCREMENT,
    nombre varchar(45) NOT NULL
);

CREATE TABLE Pais(
    idPais int PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(45) NOT NULL
);

CREATE TABLE Fabricante(
    idFabricante int PRIMARY KEY AUTO_INCREMENT,
    NombreFab varchar(45) NOT NULL
);

CREATE TABLE Modelo(
    idModelo int PRIMARY KEY AUTO_INCREMENT,
    idFabricante int NOT NULL,
    nombre VARCHAR(45) NOT NULL,
    idPais int NOT NULL,
    FOREIGN KEY (idPais) REFERENCES Pais (idPais),
    FOREIGN KEY (idFabricante) REFERENCES Fabricante (idFabricante)
);

CREATE TABLE Zapatilla(
    idZapatilla int PRIMARY KEY AUTO_INCREMENT,
    idModelo int NOT NULL,
    talla int NOT NULL,
    stock int NOT NULL,
    nombre varchar(45) NOT NULL,
    preciounitario int NOT NULL,
    FOREIGN KEY (idModelo) REFERENCES Modelo (idModelo)
);

CREATE TABLE Compra(
    numeroCompra int PRIMARY KEY AUTO_INCREMENT,
    dni int NOT NULL,
    fechaHora DATETIME NOT NULL,
    FOREIGN KEY (dni) REFERENCES Cliente (dni)
);

CREATE TABLE DetalleCompra(
    idDetalleCompra int PRIMARY KEY AUTO_INCREMENT,
    numeroCompra int NOT NULL,
    idModelo int NOT NULL,
    talle int NOT NULL,
    idZapatilla int NOT NULL,
    precioUnitario int NOT NULL,
    cantidad int NOT NULL,
    FOREIGN KEY (numeroCompra) REFERENCES Compra (numeroCompra),
    FOREIGN KEY (idModelo) REFERENCES Modelo (idModelo),
    FOREIGN KEY (idZapatilla) REFERENCES Zapatilla (idZapatilla)
);

CREATE TABLE RazonDevolucion(
    idRazon int PRIMARY KEY AUTO_INCREMENT,
    Descripcion varchar(45) NOT NULL
);

CREATE TABLE Devolucion(
    idDevolucion int PRIMARY KEY AUTO_INCREMENT,
    dni int NOT NULL,
    idRazon int NOT NULL,
    fechaHora DATETIME NOT NULL,
    FOREIGN KEY (idRazon) REFERENCES RazonDevolucion (idRazon),
    FOREIGN KEY (dni) REFERENCES Cliente (dni)
);

CREATE TABLE ModeloColor(
    idModelo int NOT NULL,
    idColor int NOT NULL,
    PRIMARY KEY (idModelo, idColor),
    FOREIGN KEY (idModelo) REFERENCES Modelo (idModelo),
    FOREIGN KEY (idColor) REFERENCES Color (idColor)
);

CREATE TABLE Opinion(
    idOpinion int NOT NULL DEFAULT 0,
    idModelo int NOT NULL,
    dni int NOT NULL,
    fechaHora DATETIME NOT NULL,
    descripcion VARCHAR(45) NOT NULL,
    puntaje DECIMAL(2,1) NOT NULL,
    PRIMARY KEY (idModelo, fechaHora, dni),
    FOREIGN KEY (idModelo) REFERENCES Modelo (idModelo),
    FOREIGN KEY (dni) REFERENCES Cliente (dni)
);

COMMIT;
