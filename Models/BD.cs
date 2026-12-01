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
    public const int CancelacionRegistrada = 1;
    public const int InscripcionNoPertenece = 2;
    public const int InscripcionYaCancelada = 3;
    public const int EncuentroYaComenzo = 4;
    public const int ErrorAlCancelarInscripcion = 5;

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
                "dbo.Talleres_ObtenerPaginados",
                new { pOffset = cantidadYaMostrada },
                commandType: CommandType.StoredProcedure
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
                "dbo.Talleres_ObtenerPorId",
                new { pId = id },
                commandType: CommandType.StoredProcedure
            );
        }
    }

    public static Encuentro? ObtenerEncuentro(int idEncuentro)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return connection.QueryFirstOrDefault<Encuentro>(
                "dbo.Encuentros_ObtenerPorId",
                new { pIdEncuentro = idEncuentro },
                commandType: CommandType.StoredProcedure
            );
        }
    }

    public static List<Encuentro> ObtenerEncuentrosFuturos(int idTaller)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return connection.Query<Encuentro>(
                "dbo.Encuentros_ObtenerFuturosPorTaller",
                new { pIdTaller = idTaller },
                commandType: CommandType.StoredProcedure
            ).ToList();
        }
    }

    public static int? ObtenerLugaresDisponibles(int idEncuentro)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return connection.QueryFirstOrDefault<int?>(
                "dbo.Inscripciones_LugaresDisponibles",
                new { pIdEncuentro = idEncuentro },
                commandType: CommandType.StoredProcedure
            );
        }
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
                int resultado = connection.QueryFirstOrDefault<int>(
                    "dbo.Inscripciones_Registrar",
                    new
                    {
                        pIdEncuentro = idEncuentro,
                        pIdUsuario = idUsuario,
                        pLunes = lunes,
                        pLunesSiguiente = lunesSiguiente,
                        pAhora = DateTime.Now
                    },
                    transaction,
                    commandType: CommandType.StoredProcedure
                );

                transaction.Commit();
                return resultado;
            }
        }
    }

    public static List<Inscripcion> ObtenerInscripcionesUsuario(int idUsuario)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            return connection.Query<Inscripcion>(
                "dbo.Inscripciones_ObtenerPorUsuario",
                new { pIdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure
            ).ToList();
        }
    }

    public static int CancelarInscripcion(int idInscripcion, int idUsuario)
    {
        using (SqlConnection connection = new SqlConnection(ConnectionString))
        {
            connection.Open();
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                int resultado = connection.QueryFirstOrDefault<int>(
                    "dbo.Inscripciones_Cancelar",
                    new
                    {
                        pIdInscripcion = idInscripcion,
                        pIdUsuario = idUsuario,
                        pAhora = DateTime.Now
                    },
                    transaction,
                    commandType: CommandType.StoredProcedure
                );

                transaction.Commit();
                return resultado;
            }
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
