USE CalificacionesPorMateria;
GO

ALTER TABLE Estudiante ADD
    nombre VARCHAR(100) NULL,
    matricula VARCHAR(20) NULL;
GO

UPDATE Estudiante SET nombre = 'Freddo Goddofredo', matricula = '2026-0001' WHERE idEstudiante = 1;
UPDATE Estudiante SET nombre = 'Wildomero Bardo', matricula = '2026-0002' WHERE idEstudiante = 2;
UPDATE Estudiante SET nombre = 'Juan Elias', matricula = '2026-0003' WHERE idEstudiante = 3;
UPDATE Estudiante SET nombre = 'Josue Martin', matricula = '2026-0004' WHERE idEstudiante = 4;
UPDATE Estudiante SET nombre = 'Jorge Coladero', matricula = '2026-0005' WHERE idEstudiante = 5;
GO

ALTER TABLE Estudiante ALTER COLUMN nombre VARCHAR(100) NOT NULL;
ALTER TABLE Estudiante ALTER COLUMN matricula VARCHAR(20) NOT NULL;

ALTER TABLE Estudiante ADD CONSTRAINT
    UQ_Estudiante_Matricula UNIQUE (matricula);
GO