namespace Backend.Repositories.Custumer.Interfaces
{
    using Backend.Models.Custumer;
    public interface ICustumerBAR
    {
        Task<Custumer> Create(Custumer custumer);
        Task<Custumer> GetById(int id);
        Task<List<Custumer>> GetAll(int pageNumber = 1, int pageSize = 10, int? id = null);
        Task<Custumer> Update(int id, Custumer custumer);
        Task<bool> Delete(int id);
    }
}
