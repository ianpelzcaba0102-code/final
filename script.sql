USE [master];
GO

IF DB_ID(N'TalleresDB') IS NOT NULL
BEGIN
    ALTER DATABASE [TalleresDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [TalleresDB];
END;
GO

CREATE DATABASE [TalleresDB];
GO

USE [TalleresDB];
GO

CREATE TABLE dbo.Usuarios (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Email VARCHAR(254) NOT NULL UNIQUE,
    NombreUsuario VARCHAR(50) NOT NULL UNIQUE,
    Contrasena VARCHAR(50) NOT NULL,
    Nombre VARCHAR(50) NOT NULL,
    Apellido VARCHAR(50) NOT NULL
);
GO

CREATE TABLE dbo.Categorias (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL
);
GO

CREATE TABLE dbo.Talleres (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(500) NOT NULL,
    Imagen VARCHAR(200) NOT NULL,
    IdCategoria INT NOT NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Talleres_Activo DEFAULT (1),
    CONSTRAINT FK_Talleres_Categorias
        FOREIGN KEY (IdCategoria) REFERENCES dbo.Categorias(Id)
);
GO

CREATE TABLE dbo.Encuentros (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdTaller INT NOT NULL,
    FechaHora DATETIME NOT NULL,
    DuracionMinutos INT NOT NULL,
    Cupo INT NOT NULL,
    CONSTRAINT FK_Encuentros_Talleres
        FOREIGN KEY (IdTaller) REFERENCES dbo.Talleres(Id)
);
GO

CREATE TABLE dbo.Inscripciones (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdEncuentro INT NOT NULL,
    IdUsuario INT NOT NULL,
    FechaInscripcion DATETIME NOT NULL,
    Cancelado BIT NOT NULL CONSTRAINT DF_Inscripciones_Cancelado DEFAULT (0),
    FechaCancelacion DATETIME NULL,
    CONSTRAINT FK_Inscripciones_Encuentros
        FOREIGN KEY (IdEncuentro) REFERENCES dbo.Encuentros(Id),
    CONSTRAINT FK_Inscripciones_Usuarios
        FOREIGN KEY (IdUsuario) REFERENCES dbo.Usuarios(Id)
);
GO

INSERT INTO dbo.Categorias (Nombre)
VALUES
    ('Tecnología'),
    ('Arte'),
    ('Deportes'),
    ('Música'),
    ('Idiomas');
GO

INSERT INTO dbo.Talleres (Nombre, Descripcion, Imagen, IdCategoria, Activo)
VALUES
    ('Robótica para principiantes', 'Construí y programá robots sencillos mientras aprendés conceptos básicos de electrónica. No se requiere experiencia previa.', 'robotica.jpg', 1, 1),
    ('Programación con Python', 'Aprendé los fundamentos de Python creando pequeños programas. El taller incluye ejercicios prácticos para resolver problemas cotidianos.', 'python.jpg', 1, 1),
    ('Diseño e impresión 3D', 'Conocé las herramientas para diseñar objetos tridimensionales y prepararlos para impresión. Al final crearás un modelo propio.', 'impresion3d.jpg', 1, 1),
    ('Desarrollo de videojuegos', 'Explorá las etapas de creación de un videojuego y armá una experiencia interactiva sencilla. Trabajarás con lógica, diseño y pruebas.', 'videojuegos.jpg', 1, 1),
    ('Dibujo y observación', 'Practicá técnicas de dibujo a partir de objetos y escenas cotidianas. Aprenderás a observar formas, proporciones y luces.', 'dibujo.jpg', 2, 1),
    ('Pintura acrílica', 'Experimentá con colores y pinceladas usando pintura acrílica. Crearás una obra propia y conocerás técnicas de composición.', 'pintura-acrilica.jpg', 2, 1),
    ('Cerámica inicial', 'Modelá piezas simples en arcilla y aprendé técnicas básicas de construcción manual. El taller combina práctica y exploración de formas.', 'ceramica.jpg', 2, 1),
    ('Fotografía creativa', 'Aprendé a componer imágenes y aprovechar la luz disponible. Pondrás en práctica distintas ideas fotográficas con cámara o celular.', 'fotografia.jpg', 2, 1),
    ('Iniciación al fútbol', 'Practicá conducción, pases y coordinación mediante juegos en equipo. Las actividades se adaptan a distintos niveles de experiencia.', 'futbol.jpg', 3, 1),
    ('Vóley recreativo', 'Aprendé las técnicas esenciales del vóley con ejercicios individuales y grupales. El taller prioriza el juego y la colaboración.', 'voley.jpg', 3, 1),
    ('Yoga y movimiento', 'Explorá posturas básicas, respiración y movimientos suaves. Cada encuentro propone una práctica accesible para distintos niveles.', 'yoga.jpg', 3, 1),
    ('Ajedrez para todos', 'Aprendé las reglas y principios estratégicos del ajedrez. Resolverás desafíos y jugarás partidas amistosas.', 'ajedrez.jpg', 3, 1),
    ('Guitarra desde cero', 'Aprendé acordes, ritmos y melodías sencillas en guitarra. No necesitás conocimientos musicales previos.', 'guitarra.jpg', 4, 1),
    ('Canto grupal', 'Practicá respiración, afinación y expresión vocal en grupo. El repertorio incluye canciones de distintos estilos.', 'canto.jpg', 4, 1),
    ('Percusión latina', 'Conocé ritmos latinoamericanos y practicá patrones básicos de percusión. Podrás participar con instrumentos o elementos cotidianos.', 'percusion.jpg', 4, 1),
    ('Producción musical inicial', 'Descubrí los pasos básicos para crear y organizar una pieza musical digital. Trabajarás con ritmo, estructura y sonidos.', 'produccion-musical.jpg', 4, 1),
    ('Inglés conversacional', 'Practicá vocabulario y expresiones útiles para conversaciones cotidianas. Las actividades incluyen diálogos y juegos de comunicación.', 'ingles.jpg', 5, 1),
    ('Francés inicial', 'Aprendé saludos, frases básicas y vocabulario frecuente en francés. También conocerás aspectos culturales de distintas regiones francófonas.', 'frances.jpg', 5, 1),
    ('Italiano para principiantes', 'Iniciate en la pronunciación y las expresiones más comunes del italiano. Practicarás situaciones simples de viaje y presentación personal.', 'italiano.jpg', 5, 1),
    ('Portugués práctico', 'Aprendé expresiones y vocabulario para comunicarte en portugués en situaciones cotidianas. El taller combina escucha y conversación guiada.', 'portugues.jpg', 5, 1);
GO

INSERT INTO dbo.Usuarios (Email, NombreUsuario, Contrasena, Nombre, Apellido)
VALUES
    ('ana.prueba@example.com', 'usuario_prueba1', 'Prueba123', 'Ana', 'García'),
    ('bruno.prueba@example.com', 'usuario_prueba2', 'Prueba123', 'Bruno', 'López'),
    ('carla.prueba@example.com', 'usuario_prueba3', 'Prueba123', 'Carla', 'Martínez');
GO

INSERT INTO dbo.Encuentros (IdTaller, FechaHora, DuracionMinutos, Cupo)
VALUES
    (1, '2026-11-10T10:00:00', 90, 12),
    (1, '2026-11-24T10:00:00', 90, 2),
    (2, '2026-11-15T14:00:00', 120, 15),
    (2, '2026-11-27T14:00:00', 120, 15),
    (3, '2026-11-20T10:00:00', 120, 10),
    (3, '2026-12-05T10:00:00', 120, 10),
    (4, '2026-11-25T16:00:00', 90, 16),
    (4, '2026-12-10T16:00:00', 90, 16),
    (5, '2026-11-29T10:00:00', 90, 12),
    (5, '2026-12-15T10:00:00', 90, 12),
    (6, '2026-11-18T14:00:00', 90, 14),
    (6, '2026-12-20T14:00:00', 90, 14),
    (7, '2026-11-21T10:00:00', 120, 10),
    (7, '2026-12-21T10:00:00', 120, 10),
    (8, '2026-11-23T16:00:00', 90, 12),
    (8, '2026-12-22T16:00:00', 90, 12),
    (9, '2026-11-26T10:00:00', 90, 16),
    (9, '2026-12-23T10:00:00', 90, 16),
    (10, '2026-11-28T14:00:00', 120, 10),
    (10, '2026-12-24T14:00:00', 120, 10),
    (11, '2026-12-01T10:00:00', 90, 14),
    (11, '2026-12-25T10:00:00', 90, 14),
    (12, '2026-12-02T16:00:00', 90, 14),
    (12, '2026-12-26T16:00:00', 90, 14),
    (13, '2026-12-03T10:00:00', 90, 12),
    (13, '2026-12-27T10:00:00', 90, 12),
    (14, '2026-12-04T14:00:00', 120, 12),
    (14, '2026-12-28T14:00:00', 120, 12),
    (15, '2026-12-06T10:00:00', 90, 14),
    (15, '2026-12-29T10:00:00', 90, 14),
    (16, '2026-12-07T16:00:00', 90, 12),
    (16, '2026-12-30T16:00:00', 90, 12),
    (17, '2026-12-08T10:00:00', 90, 14),
    (17, '2026-12-31T10:00:00', 90, 14),
    (18, '2026-12-09T14:00:00', 90, 12),
    (18, '2026-12-12T14:00:00', 90, 12),
    (19, '2026-11-19T10:00:00', 90, 14),
    (19, '2026-12-13T10:00:00', 90, 14),
    (20, '2026-11-30T16:00:00', 90, 12),
    (20, '2026-12-14T16:00:00', 90, 12);
GO

INSERT INTO dbo.Inscripciones (IdEncuentro, IdUsuario, FechaInscripcion, Cancelado, FechaCancelacion)
VALUES
    (1, 1, '2026-11-02T09:00:00', 0, NULL),
    (3, 2, '2026-11-05T09:00:00', 0, NULL),
    (2, 1, '2026-11-17T09:00:00', 0, NULL),
    (2, 2, '2026-11-17T09:15:00', 0, NULL),
    (7, 1, '2026-11-17T09:30:00', 0, NULL),
    (4, 3, '2026-11-16T10:00:00', 1, '2026-11-17T11:00:00'),
    (5, 3, '2026-11-17T10:00:00', 0, NULL),
    (19, 3, '2026-11-17T10:15:00', 0, NULL),
    (11, 1, '2026-11-17T10:30:00', 0, NULL),
    (21, 3, '2026-11-17T10:45:00', 0, NULL);
GO

-- Para una base existente, ejecutar desde este USE y no desde el bloque que recrea TalleresDB.
USE [TalleresDB];
GO

CREATE OR ALTER PROCEDURE dbo.Talleres_ObtenerPaginados
    @pOffset INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT t.Id, t.Nombre, t.Descripcion, t.Imagen, t.IdCategoria, t.Activo,
           c.Nombre AS NombreCategoria
    FROM dbo.Talleres AS t
    INNER JOIN dbo.Categorias AS c ON t.IdCategoria = c.Id
    WHERE t.Activo = 1
    ORDER BY t.Id
    OFFSET @pOffset ROWS FETCH NEXT 8 ROWS ONLY;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Talleres_ObtenerPorId
    @pId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT t.Id, t.Nombre, t.Descripcion, t.Imagen, t.IdCategoria, t.Activo,
           c.Nombre AS NombreCategoria
    FROM dbo.Talleres AS t
    INNER JOIN dbo.Categorias AS c ON t.IdCategoria = c.Id
    WHERE t.Id = @pId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Encuentros_ObtenerPorId
    @pIdEncuentro INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, IdTaller, FechaHora, DuracionMinutos, Cupo
    FROM dbo.Encuentros
    WHERE Id = @pIdEncuentro;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Encuentros_ObtenerFuturosPorTaller
    @pIdTaller INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, IdTaller, FechaHora, DuracionMinutos, Cupo
    FROM dbo.Encuentros
    WHERE IdTaller = @pIdTaller AND FechaHora > GETDATE()
    ORDER BY FechaHora;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Inscripciones_LugaresDisponibles
    @pIdEncuentro INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT e.Cupo - COUNT(i.Id)
    FROM dbo.Encuentros AS e
    LEFT JOIN dbo.Inscripciones AS i
        ON i.IdEncuentro = e.Id AND i.Cancelado = 0
    WHERE e.Id = @pIdEncuentro
    GROUP BY e.Cupo;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Inscripciones_ObtenerPorUsuario
    @pIdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT i.Id, i.IdEncuentro, i.IdUsuario, i.FechaInscripcion,
           i.Cancelado, i.FechaCancelacion, t.Nombre AS NombreTaller,
           e.FechaHora, e.DuracionMinutos
    FROM dbo.Inscripciones AS i
    INNER JOIN dbo.Encuentros AS e ON i.IdEncuentro = e.Id
    INNER JOIN dbo.Talleres AS t ON e.IdTaller = t.Id
    WHERE i.IdUsuario = @pIdUsuario
    ORDER BY e.FechaHora DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Inscripciones_Registrar
    @pIdEncuentro INT,
    @pIdUsuario INT,
    @pLunes DATETIME,
    @pLunesSiguiente DATETIME,
    @pAhora DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IdUsuarioEncontrado INT;
    SELECT @IdUsuarioEncontrado = Id
    FROM dbo.Usuarios WITH (UPDLOCK, HOLDLOCK)
    WHERE Id = @pIdUsuario;

    IF @IdUsuarioEncontrado IS NULL
    BEGIN
        SELECT 5 AS Resultado;
        RETURN;
    END;

    DECLARE @IdTaller INT;
    DECLARE @FechaHora DATETIME;
    DECLARE @Cupo INT;

    SELECT @IdTaller = IdTaller, @FechaHora = FechaHora, @Cupo = Cupo
    FROM dbo.Encuentros WITH (UPDLOCK, HOLDLOCK)
    WHERE Id = @pIdEncuentro;

    IF @IdTaller IS NULL
    BEGIN
        SELECT 6 AS Resultado;
        RETURN;
    END;

    DECLARE @Activo BIT;
    SELECT @Activo = Activo
    FROM dbo.Talleres WITH (UPDLOCK, HOLDLOCK)
    WHERE Id = @IdTaller;

    IF ISNULL(@Activo, 0) = 0
    BEGIN
        SELECT 8 AS Resultado;
        RETURN;
    END;

    IF @FechaHora <= @pAhora
    BEGIN
        SELECT 9 AS Resultado;
        RETURN;
    END;

    IF EXISTS (
        SELECT 1
        FROM dbo.Inscripciones
        WHERE IdUsuario = @pIdUsuario
          AND IdEncuentro = @pIdEncuentro
          AND Cancelado = 0
    )
    BEGIN
        SELECT 2 AS Resultado;
        RETURN;
    END;

    DECLARE @InscripcionesEncuentro INT;
    SELECT @InscripcionesEncuentro = COUNT(*)
    FROM dbo.Inscripciones
    WHERE IdEncuentro = @pIdEncuentro AND Cancelado = 0;

    IF @InscripcionesEncuentro >= @Cupo
    BEGIN
        SELECT 3 AS Resultado;
        RETURN;
    END;

    DECLARE @InscripcionesSemana INT;
    SELECT @InscripcionesSemana = COUNT(*)
    FROM dbo.Inscripciones AS i
    INNER JOIN dbo.Encuentros AS e ON i.IdEncuentro = e.Id
    WHERE i.IdUsuario = @pIdUsuario
      AND i.Cancelado = 0
      AND e.FechaHora >= @pLunes
      AND e.FechaHora < @pLunesSiguiente;

    IF @InscripcionesSemana >= 2
    BEGIN
        SELECT 4 AS Resultado;
        RETURN;
    END;

    INSERT INTO dbo.Inscripciones
        (IdEncuentro, IdUsuario, FechaInscripcion, Cancelado, FechaCancelacion)
    VALUES
        (@pIdEncuentro, @pIdUsuario, GETDATE(), 0, NULL);

    IF @@ROWCOUNT <> 1
    BEGIN
        SELECT 7 AS Resultado;
        RETURN;
    END;

    SELECT 1 AS Resultado;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Inscripciones_Cancelar
    @pIdInscripcion INT,
    @pIdUsuario INT,
    @pAhora DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FechaHora DATETIME;
    DECLARE @Cancelado BIT;

    SELECT @FechaHora = e.FechaHora, @Cancelado = i.Cancelado
    FROM dbo.Inscripciones AS i WITH (UPDLOCK, HOLDLOCK)
    INNER JOIN dbo.Encuentros AS e WITH (UPDLOCK, HOLDLOCK)
        ON i.IdEncuentro = e.Id
    WHERE i.Id = @pIdInscripcion AND i.IdUsuario = @pIdUsuario;

    IF @FechaHora IS NULL
    BEGIN
        SELECT 2 AS Resultado;
        RETURN;
    END;

    IF @Cancelado = 1
    BEGIN
        SELECT 3 AS Resultado;
        RETURN;
    END;

    IF @FechaHora <= @pAhora
    BEGIN
        SELECT 4 AS Resultado;
        RETURN;
    END;

    UPDATE dbo.Inscripciones
    SET Cancelado = 1, FechaCancelacion = GETDATE()
    WHERE Id = @pIdInscripcion
      AND IdUsuario = @pIdUsuario
      AND Cancelado = 0;

    IF @@ROWCOUNT <> 1
    BEGIN
        SELECT 5 AS Resultado;
        RETURN;
    END;

    SELECT 1 AS Resultado;
END;
GO
