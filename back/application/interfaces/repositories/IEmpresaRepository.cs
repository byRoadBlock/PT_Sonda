using domain.entities;
using domain.dto;

namespace application.interfaces.repositories;

public interface IEmpresaRepository
{
    Task<int> CreateAsync(EmpresaDto e, CancellationToken ct = default);
    Task<Empresa?> GetByIdAsync(int IdEmpresa, CancellationToken ct = default);
    // Task<IEnumerable<Empresa>> GetAllAsync(CancellationToken ct = default);
    Task<IEnumerable<EmpresaDto>> GetAllAsync(int idEmpresa, CancellationToken ct = default);
    Task<int> GetCountEmpresasAsync(CancellationToken ct = default);
    Task<bool> UpdateAsync(EmpresaDto e, CancellationToken ct = default);
    Task<bool> DeleteAsync(int IdEmpresa, CancellationToken ct = default);

}