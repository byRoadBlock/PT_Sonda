using domain.dto;
using application.interfaces.helpers;
using application.interfaces.repositories;
using System.Linq.Expressions;


namespace infrastructure.helpers
{
    public class HelperSucursal(ISucursalRepository repo) : IHelperBase<SucursalDto>
    {
        /// <summary>
        /// Repositorio de sucursales.
        /// </summary>
        private readonly ISucursalRepository _repo = repo;

        public async Task<IEnumerable<SucursalDto>> GetAll(int idEmpresa)
        {
            return await _repo.GetAllAsync(idEmpresa);
        }

        public async Task<SucursalDto> GetById(int id)
        {
            var dato = await _repo.GetByIdAsync(id);
            if (dato == null)
                return null!;

            var entidad = new SucursalDto()
            {
                IdSucursal = dato.IdSucursal,
                IdEmpresa = dato.IdEmpresa,
                NombreSucursal = dato.NombreSucursal,
                Ciudad = dato.Ciudad,
                InformacionAdicional = dato.InformacionAdicional
            };
            return entidad;
        }

        public async Task<int> Create(SucursalDto dto)
        {
            var IdSucursal = await _repo.CreateAsync(dto);
            return IdSucursal;
        }

        public async Task<bool> Update(int id, SucursalDto dto)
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