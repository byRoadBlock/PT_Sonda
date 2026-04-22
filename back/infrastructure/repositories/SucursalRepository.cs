using domain.entities;
using domain.dto;
using application.interfaces.repositories;
using Microsoft.Extensions.Logging;
using Dapper;
using Newtonsoft.Json;

namespace infrastructure.repositories;

public class SucursalRepository : ISucursalRepository
{
    private readonly SqliteConnectionFactory _factory;
    private readonly ILogger<SucursalRepository> _log;
    public SucursalRepository(SqliteConnectionFactory factory, ILogger<SucursalRepository> log)
    {
        _factory = factory;
        _log = log;
    }

    public async Task<int> CreateAsync(SucursalDto s, CancellationToken ct = default)
    {
        using var conn = _factory.CreateConnection();
        string[] dataInfo = s.InformacionAdicional.Split(',');
        var info = new InformacionAdicional() { CantidadEmpleados = int.Parse(dataInfo[0]), MetrosCuadrados = decimal.Parse(dataInfo[1]), HorarioAtencion = dataInfo[2] };
        s.InformacionAdicional = JsonConvert.SerializeObject(info);
        const string sql = @"
                            INSERT INTO Sucursal (IdEmpresa, NombreSucursal, Ciudad, InformacionAdicional)
                            VALUES (@IdEmpresa, @NombreSucursal, @Ciudad, @InformacionAdicional);
                            SELECT last_insert_rowid();";


        var IdSucursal = await conn.ExecuteScalarAsync<long>(sql, s);
        _log.LogInformation("query sucursal: {id} {sql}", IdSucursal, sql);
        return (int)IdSucursal;
    }

    public async Task<Sucursal?> GetByIdAsync(int IdSucursal, CancellationToken ct = default)
    {
        try
        {
            using var conn = _factory.CreateConnection();
            const string sql = "SELECT * FROM Sucursal WHERE IdSucursal = @IdSucursal";
            _log.LogInformation("query sucursalid: {sql}", sql);
            return await conn.QuerySingleOrDefaultAsync<Sucursal>(sql, new { IdSucursal = IdSucursal });
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Error retrieving sucursal by id {Id}", IdSucursal);
            return null;
        }
    }

    public async Task<IEnumerable<SucursalDto>> GetAllAsync(int idEmpresa, CancellationToken ct = default)
    {
        try
        {
            using var conn = _factory.CreateConnection();
            Console.WriteLine("conexion: " + conn.ConnectionString);
            conn.Open();

            const string sql = "SELECT IdEmpresa, IdSucursal, NombreSucursal, Ciudad, InformacionAdicional FROM Sucursal WHERE IdEmpresa = @IdEmpresa ";
            _log.LogInformation("query todas las sucursales: {sql}", sql);


            var result = await conn.QueryAsync<SucursalDto>(sql, new { IdEmpresa = idEmpresa });
            _log.LogInformation("Result: {Result}", result);
            return result;
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Error retrieving all sucursales");
            return Enumerable.Empty<SucursalDto>();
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
            return 0;
        }
    }

    public async Task<bool> UpdateAsync(SucursalDto s, CancellationToken ct = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = @"
                            UPDATE Sucursal
                            SET IdEmpresa = @IdEmpresa, NombreSucursal = @NombreSucursal, Ciudad = @Ciudad, InformacionAdicional = @InformacionAdicional
                            WHERE IdSucursal = @IdSucursal";

        _log.LogInformation("query actualizar sucursal: {sql}", sql);
        var rowsAffected = await conn.ExecuteAsync(sql, s);
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int IdSucursal, CancellationToken ct = default)
    {
        using var conn = _factory.CreateConnection();
        const string sql = "DELETE FROM Sucursal WHERE IdSucursal = @IdSucursal";

        _log.LogInformation("query eliminar sucursal: {sql}", sql);
        var rowsAffected = await conn.ExecuteAsync(sql, new { IdSucursal = IdSucursal });
        return rowsAffected > 0;
    }

}
