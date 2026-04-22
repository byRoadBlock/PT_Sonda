using domain.dto;
using application.interfaces.helpers;
using application.interfaces.repositories;
using System.Linq.Expressions;


namespace infrastructure.helpers
{
    public class HelperEmpresa(IEmpresaRepository repo) : IHelperBase<EmpresaDto>
    {
        /// <summary>
        /// Repositorio de empresas.
        /// </summary>
        private readonly IEmpresaRepository _repo = repo;

        public async Task<IEnumerable<EmpresaDto>> GetAll(int idEmpresa )
        {
            return await _repo.GetAllAsync(idEmpresa);
        }

        public async Task<EmpresaDto> GetById(int id)
        {
            var dato = await _repo.GetByIdAsync(id);
            if (dato == null)
                return null!;

            var entidad = new EmpresaDto()
            {
                IdEmpresa = dato.IdEmpresa,
                NombreEmpresa = dato.NombreEmpresa,
                RutEmpresa = dato.RutEmpresa,
                Estado = dato.Estado
            };
            return entidad;
        }

        public async Task<int> Create(EmpresaDto dto)
        {
            var IdEmpresa = await _repo.CreateAsync(dto);
            return IdEmpresa;
        }

        public async Task<bool> Update(int id, EmpresaDto dto)
        {
            var item = await _repo.GetByIdAsync(id);
            Console.WriteLine(item);
            if (item == null) return false;

            return await _repo.UpdateAsync(dto);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}