

namespace application.interfaces.helpers
{
    public interface IHelperBase<T> where T : class
    {
        Task<bool> Update(int id, T entidad);
        Task<T> GetById(int id);
        Task<bool> Delete(int id);
        Task<int> Create(T entidad);
        Task<IEnumerable<T>> GetAll(int id);
    }
}