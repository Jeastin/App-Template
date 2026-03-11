namespace Backend.Services.Custumer
{
    using Backend.Models.Custumer;
    using Backend.Repositories.Custumer.Interfaces;
    using Backend.Repositories.User.Interfaces;
    using Backend.Services.Custumer.Interfaces;
    public class CustumerService : ICustumerService
    {
        private readonly ICustumerBAR _custumerRespository;

        public CustumerService(ICustumerBAR custumerRespository)
        {
            _custumerRespository = custumerRespository;
        }
        public Task<Custumer> Create(Custumer custumer)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Custumer>> GetAll(int pageNumber = 1, int pageSize = 10)
        {
           return _custumerRespository.GetAll(pageNumber, pageSize);
        }

        public Task<Custumer> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Custumer> Update(int id, Custumer custumer)
        {
            throw new NotImplementedException();
        }
    }
}
