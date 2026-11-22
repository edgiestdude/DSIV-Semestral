using System.Data;
using HerramientasVentas.Exceptions;
using HerramientasVentas.Models;
using Microsoft.Data.SqlClient;

namespace HerramientasVentas.Data;

// ===================== CAPA DE DATOS (SQL Server + Procedimientos Almacenados) =====================
// Implementa la misma interfaz que el repositorio en memoria,
// por eso el resto de capas no necesita cambios.
public class SqlHerramientaRepository : IHerramientaRepository
{
    private readonly string _cadena;

    public SqlHerramientaRepository(IConfiguration config)
    {
        _cadena = config.GetConnectionString("HerramientasDB")
                  ?? throw new InvalidOperationException("Falta la cadena de conexión 'HerramientasDB' en appsettings.json.");
    }

    public IEnumerable<Herramienta> ObtenerTodas()
    {
        var lista = new List<Herramienta>();
        using var con = new SqlConnection(_cadena);
        using var cmd = Comando(con, "dbo.sp_Herramientas_Listar");
        con.Open();
        using var rd = cmd.ExecuteReader();
        while (rd.Read()) lista.Add(Leer(rd));
        return lista;
    }

    public Herramienta? ObtenerPorId(int id)
    {
        using var con = new SqlConnection(_cadena);
        using var cmd = Comando(con, "dbo.sp_Herramientas_ObtenerPorId");
        cmd.Parameters.AddWithValue("@Id", id);
        con.Open();
        using var rd = cmd.ExecuteReader();
        return rd.Read() ? Leer(rd) : null;
    }

    public Herramienta Agregar(Herramienta h)
    {
        try
        {
            using var con = new SqlConnection(_cadena);
            using var cmd = Comando(con, "dbo.sp_Herramientas_Insertar");
            Parametros(cmd, h);
            con.Open();
            h.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return h;
        }
        catch (SqlException ex) when (EsDuplicado(ex))
        {
            throw new ConflictoException("Ya existe esa herramienta con la misma marca y tipo.");
        }
    }

    public bool Actualizar(Herramienta h)
    {
        try
        {
            using var con = new SqlConnection(_cadena);
            using var cmd = Comando(con, "dbo.sp_Herramientas_Actualizar");
            Parametros(cmd, h);
            cmd.Parameters.AddWithValue("@Id", h.Id);
            con.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
        catch (SqlException ex) when (EsDuplicado(ex))
        {
            throw new ConflictoException("Ya existe esa herramienta con la misma marca y tipo.");
        }
    }

    public bool Eliminar(int id)
    {
        using var con = new SqlConnection(_cadena);
        using var cmd = Comando(con, "dbo.sp_Herramientas_Eliminar");
        cmd.Parameters.AddWithValue("@Id", id);
        con.Open();
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    // ---------- Auxiliares ----------
    private static SqlCommand Comando(SqlConnection con, string procedimiento) =>
        new(procedimiento, con) { CommandType = CommandType.StoredProcedure };

    private static Herramienta Leer(SqlDataReader rd) => new()
    {
        Id = rd.GetInt32(0),
        Nombre = rd.GetString(1),
        Marca = rd.GetString(2),
        Tipo = rd.GetString(3),
        Precio = rd.GetDecimal(4)
    };

    private static void Parametros(SqlCommand cmd, Herramienta h)
    {
        cmd.Parameters.AddWithValue("@Nombre", h.Nombre);
        cmd.Parameters.AddWithValue("@Marca", h.Marca);
        cmd.Parameters.AddWithValue("@Tipo", h.Tipo);
        cmd.Parameters.Add(new SqlParameter("@Precio", SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = h.Precio });
    }

    // 2627 = violación de UNIQUE constraint, 2601 = índice único duplicado
    private static bool EsDuplicado(SqlException ex) => ex.Number is 2627 or 2601;
}
