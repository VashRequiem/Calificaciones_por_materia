USE CalificacionesPorMateria;
GO
CREATE TABLE Usuario (
    idUsuario INT IDENTITY(1,1) PRIMARY KEY,
    nombreUsuario VARCHAR(50) NOT NULL,
    claveHash VARCHAR(64) NOT NULL,
    CONSTRAINT UQ_Usuario_NombreUsuario UNIQUE (nombreUsuario)
);
GO
INSERT INTO Usuario (nombreUsuario, claveHash)
VALUES ('admin', '240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9');
GO
