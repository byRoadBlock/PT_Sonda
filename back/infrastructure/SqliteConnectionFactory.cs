using System.Data;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace infrastructure;

// /// <summary>
// /// Creamos la conexin a la base de datos SQLite // no tenemos sql server
// /// dockerizar es muy caro usando debian, el requerimiento 
// /// no dice si puedo usar postgres
// /// </summary>
// /// <param name="cfg"></param>
// public class SqliteConnectionFactory(IConfiguration cfg)
// {
//     private readonly string _connectionString = cfg.GetConnectionString("DefaultConnection")
//             ?? throw new System.InvalidOperationException("Error de configuracion de base de datos");

//     public IDbConnection CreateConnection() => new SqliteConnection(_connectionString);
// }


public class SqliteConnectionFactory
{
    private readonly string _connectionString;
    public SqliteConnectionFactory(IConfiguration cfg) { _connectionString = cfg.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Error de configuracion de base de datos"); }
    public IDbConnection CreateConnection() => new SqliteConnection(_connectionString);
    public override string ToString() => _connectionString;
}