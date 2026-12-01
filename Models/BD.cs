using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace TallerescExtracurriculares.Models;

public static class BD
{
    public const int InscripcionRegistrada = 1;
    public const int InscripcionDuplicada = 2;
    public const int InscripcionSinCupo = 3;
    public const int LimiteSemanalAlcanzado = 4;
    public const int UsuarioInexistente = 5;
    public const int EncuentroInexistente = 6;
    public const int ErrorAlRegistrarInscripcion = 7;
    public const int TallerInactivo = 8;
    public const int EncuentroPasado = 9;

    public static string ConnectionString =
        "Server=localhost;DataBase=TalleresDB;Integrated Security=True;TrustServerCertificate=True;";

    public static List<Categoria> ObtenerCategorias()
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return connection.Query<Categoria>(
                "SELECT Id, Nombre FROM Categorias"
            ).ToList();
        }
    }

    public static List<Taller> ObtenerTalleres(int cantidadYaMostrada)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return connection.Query<Taller>(
                "SELECT t.Id, t.Nombre, t.Descripcion, t.Imagen, t.IdCategoria, t.Activo, " +
                "c.Nombre AS NombreCategoria " +
                "FROM dbo.Talleres AS t " +
                "INNER JOIN dbo.Categorias AS c ON t.IdCategoria = c.Id " +
                "WHERE t.Activo = 1 " +
                "ORDER BY t.Id " +
                "OFFSET @pOffset ROWS FETCH NEXT 8 ROWS ONLY",
                new { pOffset = cantidadYaMostrada }
            ).ToList();
        }
    }

    public static bool HayMasTalleres(int cantidadYaMostrada)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            int totalTalleresActivos = connection.QueryFirstOrDefault<int>(
                "SELECT COUNT(*) FROM dbo.Talleres WHERE Activo = 1"
            );

            return totalTalleresActivos > cantidadYaMostrada;
        }
    }

    public static Taller? ObtenerTaller(int id)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return connection.QueryFirstOrDefault<Taller>(
                "SELECT t.Id, t.Nombre, t.Descripcion, t.Imagen, t.IdCategoria, t.Activo, " +
                "c.Nombre AS NombreCategoria " +
                "FROM dbo.Talleres AS t " +
                "INNER JOIN dbo.Categorias AS c ON t.IdCategoria = c.Id " +
                "WHERE t.Id = @pId",
                new { pId = id }
            );
        }
    }

    public static Encuentro? ObtenerEncuentro(int idEncuentro)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return connection.QueryFirstOrDefault<Encuentro>(
                "SELECT Id, IdTaller, FechaHora, DuracionMinutos, Cupo " +
                "FROM dbo.Encuentros " +
                "WHERE Id = @pIdEncuentro",
                new { pIdEncuentro = idEncuentro }
            );
        }
    }

    public static List<Encuentro> ObtenerEncuentrosFuturos(int idTaller)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return connection.Query<Encuentro>(
                "SELECT Id, IdTaller, FechaHora, DuracionMinutos, Cupo " +
                "FROM dbo.Encuentros " +
                "WHERE IdTaller = @pIdTaller AND FechaHora > GETDATE() " +
                "ORDER BY FechaHora",
                new { pIdTaller = idTaller }
            ).ToList();
        }
    }

    public static int? ObtenerLugaresDisponibles(int idEncuentro)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return connection.QueryFirstOrDefault<int?>(
                "SELECT e.Cupo - COUNT(i.Id) " +
                "FROM dbo.Encuentros AS e " +
                "LEFT JOIN dbo.Inscripciones AS i " +
                "ON i.IdEncuentro = e.Id AND i.Cancelado = 0 " +
                "WHERE e.Id = @pIdEncuentro " +
                "GROUP BY e.Cupo",
                new { pIdEncuentro = idEncuentro }
            );
        }
    }

    public static bool TallerEstaActivo(int idTaller)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return TallerEstaActivo(connection, null, idTaller);
        }
    }

    private static bool TallerEstaActivo(
        SqlConnection connection,
        SqlTransaction? transaction,
        int idTaller)
    {
        return connection.QueryFirstOrDefault<bool>(
            "SELECT Activo " +
            "FROM dbo.Talleres WITH (UPDLOCK, HOLDLOCK) " +
            "WHERE Id = @pIdTaller",
            new { pIdTaller = idTaller },
            transaction
        );
    }


    public static bool ExisteInscripcionActiva(int idUsuario, int idEncuentro)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return ExisteInscripcionActiva(connection, null, idUsuario, idEncuentro);
        }
    }

    public static int ContarInscripcionesDeLaSemana(
        int idUsuario,
        DateTime lunes,
        DateTime lunesSiguiente)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return ContarInscripcionesDeLaSemana(
                connection,
                null,
                idUsuario,
                lunes,
                lunesSiguiente
            );
        }
    }

    private static bool ExisteInscripcionActiva(
        SqlConnection connection,
        SqlTransaction? transaction,
        int idUsuario,
        int idEncuentro)
    {
        int cantidad = connection.QueryFirstOrDefault<int>(
            "SELECT COUNT(*) " +
            "FROM dbo.Inscripciones " +
            "WHERE IdUsuario = @pIdUsuario " +
            "AND IdEncuentro = @pIdEncuentro " +
            "AND Cancelado = 0",
            new { pIdUsuario = idUsuario, pIdEncuentro = idEncuentro },
            transaction
        );

        return cantidad > 0;
    }

    private static int ContarInscripcionesDeLaSemana(
        SqlConnection connection,
        SqlTransaction? transaction,
        int idUsuario,
        DateTime lunes,
        DateTime lunesSiguiente)
    {
        return connection.QueryFirstOrDefault<int>(
            "SELECT COUNT(*) " +
            "FROM dbo.Inscripciones AS i " +
            "INNER JOIN dbo.Encuentros AS e ON i.IdEncuentro = e.Id " +
            "WHERE i.IdUsuario = @pIdUsuario " +
            "AND i.Cancelado = 0 " +
            "AND e.FechaHora >= @pLunes " +
            "AND e.FechaHora < @pLunesSiguiente",
            new
            {
                pIdUsuario = idUsuario,
                pLunes = lunes,
                pLunesSiguiente = lunesSiguiente
            },
            transaction
        );
    }

    public static int ContarInscripcionesActivas(int idEncuentro)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return ContarInscripcionesActivas(connection, null, idEncuentro);
        }
    }

    private static int ContarInscripcionesActivas(
        SqlConnection connection,
        SqlTransaction? transaction,
        int idEncuentro)
    {
        return connection.QueryFirstOrDefault<int>(
            "SELECT COUNT(*) " +
            "FROM dbo.Inscripciones " +
            "WHERE IdEncuentro = @pIdEncuentro AND Cancelado = 0",
            new { pIdEncuentro = idEncuentro },
            transaction
        );
    }

    public static int RegistrarInscripcion(
        int idEncuentro,
        int idUsuario,
        DateTime lunes,
        DateTime lunesSiguiente)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            connection.Open();
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                int? usuarioBloqueado = connection.QueryFirstOrDefault<int?>(
                    "SELECT Id " +
                    "FROM dbo.Usuarios WITH (UPDLOCK, HOLDLOCK) " +
                    "WHERE Id = @pIdUsuario",
                    new { pIdUsuario = idUsuario },
                    transaction
                );

                if (usuarioBloqueado is null)
                {
                    transaction.Commit();
                    return UsuarioInexistente;
                }

                Encuentro? encuentro = connection.QueryFirstOrDefault<Encuentro>(
                    "SELECT Id, IdTaller, FechaHora, Cupo " +
                    "FROM dbo.Encuentros WITH (UPDLOCK, HOLDLOCK) " +
                    "WHERE Id = @pIdEncuentro",
                    new { pIdEncuentro = idEncuentro },
                    transaction
                );

                if (encuentro is null)
                {
                    transaction.Commit();
                    return EncuentroInexistente;
                }

                if (!TallerEstaActivo(connection, transaction, encuentro.IdTaller))
                {
                    transaction.Commit();
                    return TallerInactivo;
                }

                if (encuentro.FechaHora <= DateTime.Now)
                {
                    transaction.Commit();
                    return EncuentroPasado;
                }

                if (ExisteInscripcionActiva(connection, transaction, idUsuario, idEncuentro))
                {
                    transaction.Commit();
                    return InscripcionDuplicada;
                }

                if (ContarInscripcionesActivas(connection, transaction, idEncuentro) >= encuentro.Cupo)
                {
                    transaction.Commit();
                    return InscripcionSinCupo;
                }

                if (ContarInscripcionesDeLaSemana(
                    connection,
                    transaction,
                    idUsuario,
                    lunes,
                    lunesSiguiente) >= 2)
                {
                    transaction.Commit();
                    return LimiteSemanalAlcanzado;
                }

                int registrosAfectados = connection.Execute(
                    "INSERT INTO dbo.Inscripciones " +
                    "(IdEncuentro, IdUsuario, FechaInscripcion, Cancelado, FechaCancelacion) " +
                    "VALUES (@pIdEncuentro, @pIdUsuario, GETDATE(), 0, NULL)",
                    new { pIdEncuentro = idEncuentro, pIdUsuario = idUsuario },
                    transaction
                );

                if (registrosAfectados != 1)
                {
                    transaction.Rollback();
                    return ErrorAlRegistrarInscripcion;
                }

                transaction.Commit();
                return InscripcionRegistrada;
            }
        }
    }

    public static List<Inscripcion> ObtenerInscripcionesUsuario(int idUsuario)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return connection.Query<Inscripcion>(
                "SELECT i.Id, i.IdEncuentro, i.IdUsuario, i.FechaInscripcion, " +
                "i.Cancelado, i.FechaCancelacion, t.Nombre AS NombreTaller, " +
                "e.FechaHora, e.DuracionMinutos " +
                "FROM dbo.Inscripciones AS i " +
                "INNER JOIN dbo.Encuentros AS e ON i.IdEncuentro = e.Id " +
                "INNER JOIN dbo.Talleres AS t ON e.IdTaller = t.Id " +
                "WHERE i.IdUsuario = @pIdUsuario " +
                "ORDER BY e.FechaHora DESC",
                new { pIdUsuario = idUsuario }
            ).ToList();
        }
    }

    public static Inscripcion? ObtenerInscripcionParaCancelar(int idInscripcion, int idUsuario)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return connection.QueryFirstOrDefault<Inscripcion>(
                "SELECT i.Id, i.IdEncuentro, i.IdUsuario, i.FechaInscripcion, " +
                "i.Cancelado, i.FechaCancelacion, e.FechaHora " +
                "FROM dbo.Inscripciones AS i " +
                "INNER JOIN dbo.Encuentros AS e ON i.IdEncuentro = e.Id " +
                "WHERE i.Id = @pIdInscripcion AND i.IdUsuario = @pIdUsuario",
                new { pIdInscripcion = idInscripcion, pIdUsuario = idUsuario }
            );
        }
    }

    public static bool CancelarInscripcion(int idInscripcion)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return connection.Execute(
                "UPDATE dbo.Inscripciones " +
                "SET Cancelado = 1, FechaCancelacion = GETDATE() " +
                "WHERE Id = @pId AND Cancelado = 0",
                new { pId = idInscripcion }
            ) == 1;
        }
    }

    public static bool ExisteNombreUsuarioOEmail(string pNombreUsuario, string pEmail)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return connection.QueryFirstOrDefault<int>(
                "SELECT COUNT(*) FROM dbo.Usuarios " +
                "WHERE NombreUsuario = @pNombreUsuario OR Email = @pEmail",
                new { pNombreUsuario, pEmail }
            ) > 0;
        }
    }

    public static void RegistrarUsuario(Usuario usuario)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            connection.Execute(
                "INSERT INTO dbo.Usuarios (Email, NombreUsuario, Contrasena, Nombre, Apellido) " +
                "VALUES (@Email, @NombreUsuario, @Contrasena, @Nombre, @Apellido)",
                usuario
            );
        }
    }

    public static Usuario? Login(string pNombreUsuario, string pContrasena)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return connection.QueryFirstOrDefault<Usuario>(
                "SELECT Id, Email, NombreUsuario, Contrasena, Nombre, Apellido " +
                "FROM dbo.Usuarios " +
                "WHERE NombreUsuario = @pNombreUsuario AND Contrasena = @pContrasena",
                new { pNombreUsuario, pContrasena }
            );
        }
    }
}
