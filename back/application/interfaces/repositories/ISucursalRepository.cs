using domain.dto;
using domain.entities;

namespace application.interfaces.repositories;
public interface ISucursalRepository
{
    Task<int> CreateAsync(SucursalDto e, CancellationToken ct = default);
    Task<Sucursal?> GetByIdAsync(int IdSucursal, CancellationToken ct = default);
    // Task<IEnumerable<Sucursal>> GetAllAsync(CancellationToken ct = default);
    Task<IEnumerable<SucursalDto>> GetAllAsync(int idEmpresa, CancellationToken ct = default);
    Task<int> GetCountEmpresasAsync(CancellationToken ct = default);
    Task<bool> UpdateAsync(SucursalDto e, CancellationToken ct = default);
    Task<bool> DeleteAsync(int IdSucursal, CancellationToken ct = default);
    
}