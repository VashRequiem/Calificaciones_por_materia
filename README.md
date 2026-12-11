# Calificaciones por materia

Aplicación de escritorio (Windows Forms, .NET 10) para registrar estudiantes, materias y calificaciones, y consultar el promedio de cada estudiante con un semáforo de aprobado y reprobado. Usa SQL Server como base de datos y está organizada en tres capas.

**Integrantes:** José Carlos, Gardenia y Michael Domínguez Ozuna
**Profesor:** Ramon Zorrilla

## Requisitos

- Windows con Visual Studio 2022 o superior (con la carga de trabajo de escritorio de .NET)
- SDK de .NET 10
- SQL Server (instancia por defecto en `localhost`) y SQL Server Management Studio, o cualquier herramienta que ejecute scripts `.sql`

## Cómo ponerlo en marcha

1. **Crear la base de datos.** Abre SQL Server Management Studio, conéctate a `localhost` con autenticación de Windows y ejecuta, **en este orden**, los scripts de la carpeta `BaseDatos`:
   1. `01_base_y_tablas.sql` (crea la base `CalificacionesPorMateria` y sus tablas)
   2. `02_estudiante_nombre.sql` (ajusta la tabla de estudiantes)
   3. `03_usuario.sql` (tabla de usuarios y el usuario administrador)
2. **Abrir la solución.** Abre `Calificaciones_por_materia.slnx` en Visual Studio.
3. **Ejecutar.** Pulsa F5. El proyecto de inicio es `Calificaciones_por_materia` (capa de presentación).
4. **Iniciar sesión** con:
   - Usuario: `admin`
   - Contraseña: `admin123`

### Si tu SQL Server no es `localhost`

La cadena de conexión está en `Capa_Datos/Conexion.cs`:

```
Server=localhost; Database=CalificacionesPorMateria; Integrated Security=True;
```

Cámbiala si usas otra instancia (por ejemplo `localhost\SQLEXPRESS`).

## Qué hace la aplicación

La ventana principal muestra el logo y un menú:

| Menú | Opciones |
| --- | --- |
| **Entrada** | Estudiantes, Materias y Calificaciones (altas, modificaciones y bajas) |
| **Consulta** | Estudiantes y Materias (con buscador) y Calificaciones (promedio, condición y semáforo) |
| **Sistema** | Acerca de |

- Los formularios de entrada **abren bloqueados** y se activan con el botón **Habilitar**.
- En la consulta de calificaciones las filas se pintan en **verde** si la nota aprueba y en **rosa** si reprueba.

### Reglas del sistema

- La nota va de 0 a 100 y la nota aprobatoria es 70.
- Un estudiante no puede tener dos notas en la misma materia.
- La matrícula de cada estudiante y el nombre de cada materia no se pueden repetir.
- Los créditos de una materia van de 1 a 10.
- No se puede eliminar un estudiante ni una materia que ya tenga calificaciones.

## Estructura del proyecto

| Carpeta | Capa | Contenido |
| --- | --- | --- |
| `Calificaciones_por_materia` | Presentación | Formularios, menú, login y estilos (`Tema`) |
| `Capa_negocio` | Negocio | Entidades, validaciones, reglas y el contrato `IOperacionesCrud<T>` |
| `Capa_Datos` | Datos | Consultas SQL y conexión a la base de datos |
| `BaseDatos` | Scripts | Creación de la base, tablas, datos de prueba y usuario |

Las entidades (`Calificacion`, `Estudiante`, `Materia`, `Usuario`) heredan de la clase abstracta `EntidadBase`, y las clases de negocio implementan la interfaz genérica `IOperacionesCrud<T>`.
