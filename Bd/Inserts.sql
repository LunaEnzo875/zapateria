SET AUTOCOMMIT=0;
START TRANSACTION;

USE 5to_Calzados;

INSERT INTO Cliente (idCliente,dni,nombre,apellido,nacimiento,correo) VALUES
(1,48526379,'Enzo','Luna','2008-04-04','enzoluna760@gmail.com'),
(2,47702699, 'Ezequiel', 'Lizasoain', '2007-07-06','monkicapo@gmail.com'),
(3,47396736, 'Carla', 'Gonzalez', '2007-05-12', 'carla.gonzalez@gmail.com'),
(4,47482374, 'Cliente', 'Sin especificar', '2000-01-01', 'cliente47482374@example.com');

INSERT INTO Color (idColor,nombre) VALUES
(1, 'azul'),
(2, 'rojo'),
(3, 'verde'),
(4, 'negro');

INSERT INTO Pais (idPais,nombre) VALUES
(1,'Argentina'),
(2,'Paraguay'),
(3,'Peru'),
(4,'Brasil');

INSERT INTO Fabricante (idFabricante,NombreFab) VALUES
(1, 'Nike'),
(2, 'Adidas'),
(3, 'Puma'),
(4, 'Reebok');

INSERT INTO RazonDevolucion (idRazon,Descripcion) VALUES
(1,'No son los zapatos que pedi'),
(2,'no era mi talla'),
(3,'No es el modelo que pedi'),
(4,'otro'),
(5,'El producto llego fallado');

INSERT INTO Modelo (idModelo,idFabricante,nombre,idPais) VALUES
(1, 1, 'Air Zoom', 3),
(2, 2, 'Ultraboost', 2),
(3, 3, 'RS-X', 1),
(4, 4, 'Classic Leather', 4),
(5, 1, 'Maycol alconz', 1);

INSERT INTO Zapatilla (idZapatilla,idModelo,talla,stock,nombre,preciounitario) VALUES
(1,1,30,500,'Ezequiel Lautaro Lizasoain',45000),
(2,2,30,450,'Enzo Nicolas Luna',60000),
(3,3,30,450,'Luka Pasandi Dabek',30000),
(4,4,30,450,'Sebastian Alberto Zerpa Sierra',55000),
(5,1,30,540,'Carla Gonzalez',45000),
(6,3,30,600,'celedoño',30000),
(7,2,30,777,'Maycol Kevin Alconz',60000),
(8,2,30,666,'Enzo Adriel Casimiro',60000),
(9,1,35,500,'Rodolfo Paetz',45000),
(10,2,35,450,'Eric Alejandro Aguirre Ovando',60000),
(11,3,35,450,'Alina Fiorella Martinez Roa',30000),
(12,4,35,450,'Sofia Gonzalez Acosta',55000),
(13,1,35,540,'Yanina Edith Piuca',45000),
(15,3,35,600,'Celeste Luciana Zurita',30000),
(16,2,35,777,'Tihago Pistan',60000),
(17,2,35,666,'Fabricio Valentino Cuello',60000),
(18,1,40,500,'Lujan Cristina Kirchner',45000),
(19,2,40,450,'Karen Elizabeth Escudero Suarez',60000),
(20,3,40,450,'Leonel Fernandez',30000),
(21,4,40,450,'Angel Lopez',55000),
(22,1,40,540,'Juliana Paula Lopez',45000),
(23,3,40,600,'Camila Andrea Silva',30000),
(24,2,40,777,'Diego Alejandro Silva',60000),
(25,2,40,666,'Facundo Nicolas Gomez',60000);

INSERT INTO ModeloColor (idModelo,idColor) VALUES
(1, 1),
(2, 2),
(3, 3),
(4, 4);

INSERT INTO Compra (numeroCompra,dni,fechaHora) VALUES
(1001,48526379, '2026-07-13 14:30'),
(1002,47702699, '2026-07-12 17:45'),
(1003,47396736, '2026-07-11 10:15'),
(1004,47482374, '2026-07-11 16:15');

INSERT INTO DetalleCompra (numeroCompra,idModelo,talle,idZapatilla,precioUnitario,cantidad) VALUES
(1001, 1, 30, 1, 45000, 1),
(1002, 2, 30, 2, 60000, 1),
(1003, 3, 30, 3, 30000, 2),
(1004, 4, 30, 4, 55000, 1);

INSERT INTO Devolucion (idDevolucion,dni,idRazon,fechaHora) VALUES
(1, 48526379, 1, '2026-07-13 15:00'),
(2, 47702699, 2, '2026-07-12 11:30'),
(3, 47396736, 3, '2026-07-12 09:45'),
(4, 47482374, 1, '2026-07-10 16:20');

INSERT INTO Opinion (idOpinion,dni, idModelo, fechaHora, descripcion, puntaje) VALUES
(1, 48526379, 1, '2026-07-13 16:00', 'muy comodas y livianas', 5),
(2, 47702699, 2, '2026-07-12 18:00', 'buen diseño pero caras', 4),
(3, 47396736, 3, '2026-07-11 09:30', 'excelente calidad', 5),
(4, 47482374, 4, '2026-07-10 14:00', 'papu', 2);

COMMIT;
