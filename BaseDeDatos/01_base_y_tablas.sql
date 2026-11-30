
CREATE DATABASE CalificacionesPorMateria;
GO

USE CalificacionesPorMateria;
GO


--Creo las tablas en orden para usar las llaves foraneas
CREATE TABLE Materia (
idMateria       int IDENTITY(1,1) PRIMARY KEY,
nombreMateria   VARCHAR(80) NOT NULL,
creditos		INT NOT NULL
);

CREATE TABLE Estudiante(
idEstudiante INT IDENTITY (1,1) PRIMARY KEY
);

CREATE TABLE Calificaciones(
idCalificaciones	int IDENTITY (1,1) PRIMARY KEY,
nota				DECIMAL(5,2) NOT NULL,
--Aca meto las llaves foraneas (F O R E I G N   K E Y)--
idMateria			INT NOT NULL,
idEstudiante		INT NOT NULL,
CONSTRAINT FK_CalificacionEstudiante FOREIGN KEY (idEstudiante) REFERENCES Estudiante(idEstudiante),
CONSTRAINT FK_CalificacionMateria FOREIGN KEY (idMateria) REFERENCES Materia(idMateria),

CONSTRAINT UQ_EstudianteMateria UNIQUE (idEstudiante, idMateria)
--Con (U N I Q U E) evito duplicar el alumno por materia.--
);


--Agrego datos para probar que funcionen mis tablas:

--Las materias del colegio--
INSERT INTO Materia (nombreMateria, creditos) VALUES ('Informatica', 1); 
INSERT INTO Materia (nombreMateria, creditos) VALUES ('Matematicas', 1);
INSERT INTO Materia (nombreMateria, creditos) VALUES ('Lenguaje', 1);
INSERT INTO Materia (nombreMateria, creditos) VALUES ('Ciencias Naturales',1);
INSERT INTO Materia (nombreMateria, creditos) VALUES ('Ingles',2);

--Inserto los estudiantes tras los cambios--
-- Los nombres de los estudiantes NO se guardan en la base de datos:
-- se asocian por id en la capa de negocio (EstudianteNegocio).
INSERT INTO Estudiante DEFAULT VALUES;
INSERT INTO Estudiante DEFAULT VALUES;
INSERT INTO Estudiante DEFAULT VALUES;
INSERT INTO Estudiante DEFAULT VALUES;
INSERT INTO Estudiante DEFAULT VALUES;
-- El estudiante 5 no tiene calificaciones a propósito,
-- para probar el mensaje de "no tiene calificaciones" en la aplicación.

--Calificaciones por estudiantes--
INSERT INTO Calificaciones (idEstudiante, idMateria, nota) VALUES (1,1,90);
INSERT INTO Calificaciones (idEstudiante, idMateria, nota) VALUES (1,2,90);
INSERT INTO Calificaciones (idEstudiante, idMateria, nota) VALUES (1,3,90);
INSERT INTO Calificaciones (idEstudiante, idMateria, nota) VALUES (1,4,90);
INSERT INTO Calificaciones (idEstudiante, idMateria, nota) VALUES (1,5,90);

INSERT INTO Calificaciones (idEstudiante, idMateria, nota) VALUES (2,3,69);
INSERT INTO Calificaciones (idEstudiante, idMateria, nota) VALUES (3,5,70);
INSERT INTO Calificaciones (idEstudiante, idMateria, nota) VALUES (4,2,100);

--Prueba de que funciona el UNIQUE, la comentare para evitar "errores"--
--INSERT INTO Calificaciones (idEstudiante, idMateria, nota) VALUES (1,1,85);




