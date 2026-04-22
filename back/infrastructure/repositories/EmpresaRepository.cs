using domain.entities;
using domain.dto;
using application.interfaces.repositories;
using Microsoft.Extensions.Logging;
using Dapper;

namespace infrastructure.repositories;

public class EmpresaRepository : IEmpresaRepository
{
    private readonly SqliteConnectionFactory _factory;
    private readonly ILogger<EmpresaRepository> _log;
    public EmpresaRepository(SqliteConnectionFactory factory, ILogger<EmpresaRepository> log)
    {
        _factory = factory;
        _log = log;
    }

    public async Task<int> CreateAsync(EmpresaDto e, CancellationToken ct = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"
                            INSERT INTO Empresa (NombreEmpresa, RutEmpresa, Estado)
                            VALUES (@NombreEmpresa, @RutEmpresa, @Estado);
                            SELECT last_insert_rowid();";


        var IdEmpresa = await conn.ExecuteScalarAsync<long>(sql, e);
        _log.LogInformation("query empresa: {id} {sql}", IdEmpresa, sql);
        return (int)IdEmpresa;
    }

    public async Task<Empresa?> GetByIdAsync(int IdEmpresa, CancellationToken ct = default)
    {
        try
        {
            using var conn = _factory.CreateConnection();
            const string sql = "SELECT * FROM Empresa WHERE IdEmpresa = @IdEmpresa";
            _log.LogInformation("query empresaid: {sql}", sql);
            return await conn.QuerySingleOrDefaultAsync<Empresa>(sql, new { IdEmpresa = IdEmpresa });
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Error retrieving empresa by id {Id}", IdEmpresa);
            _log.LogInformation("Error retrieving empresa by id {Id}", IdEmpresa);
            return null;
        }

    }

    public async Task<IEnumerable<EmpresaDto>> GetAllAsync(int idEmpresa, CancellationToken ct = default)
    {
        try
        {
            using var conn = _factory.CreateConnection();
            Console.WriteLine("conexion: " + conn.ConnectionString);
            conn.Open();

            const string sql = "SELECT IdEmpresa, NombreEmpresa, RutEmpresa, Estado FROM Empresa";
            _log.LogInformation("query todas las empresas: {sql}", sql);

            var result = await conn.QueryAsync<EmpresaDto>(new CommandDefinition(sql, cancellationToken: ct));
            _log.LogInformation("Result: {Result}", result);
            return result;
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Error retrieving all empresas");
            return Enumerable.Empty<EmpresaDto>();
        }
    }


    public async Task<int> GetCountEmpresasAsync(CancellationToken ct = default)
    {
        try
        {
            using var conn = _factory.CreateConnection();
            conn.Open();
            const string sql = "SELECT COUNT(*) FROM Empresa";
            _log.LogInformation("query conteo de empresas: {sql}", sql);
            var result = await conn.ExecuteScalarAsync<int>(sql);
            _log.LogInformation("Conteo de empresas: {Count}", result);
            return result;
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Error retrieving count of empresas");
            _log.LogInformation("Error retrieving count of empresas");
            return 0;
        }
    }

    public async Task<bool> UpdateAsync(EmpresaDto e, CancellationToken ct = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"
                            UPDATE Empresa
                            SET NombreEmpresa = @NombreEmpresa, RutEmpresa = @RutEmpresa, Estado = @Estado
                            WHERE IdEmpresa = @IdEmpresa";

        _log.LogInformation("query actualizar empresa: {sql}", sql);
        var rowsAffected = await conn.ExecuteAsync(sql, e);
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int IdEmpresa, CancellationToken ct = default)
    {
        try
        {
            using var conn = _factory.CreateConnection();

            const string sqlsuc = "DELETE FROM Sucursal WHERE IdEmpresa = @IdEmpresa";
            var rowsEleAffected = await conn.ExecuteAsync(sqlsuc, new { IdEmpresa = IdEmpresa });

            const string sql = "DELETE FROM Empresa WHERE IdEmpresa = @IdEmpresa";

            _log.LogInformation("query eliminar empresa: {sql}", sql);
            var rowsAffected = await conn.ExecuteAsync(sql, new { IdEmpresa = IdEmpresa });

            return rowsAffected > 0;
        }catch(Exception ex)
        {
            _log.LogError(ex, "Error deleting empresa by id {Id}", IdEmpresa);
            return false;
        }
    }

}
