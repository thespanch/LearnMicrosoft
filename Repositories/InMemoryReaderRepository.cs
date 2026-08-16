using LearnMicrosoft.Models;

namespace LearnMicrosoft.Repositories;

public class InMemoryReaderRepository:IRepository<Reader>
{
    public IEnumerable<Reader> GetAll()
    {
        throw new NotImplementedException();
    }

    public Reader GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public void Add(Reader entity)
    {
        throw new NotImplementedException();
    }

    public void Update(Reader entity)
    {
        throw new NotImplementedException();
    }

    public void Delete(Guid id)
    {
        throw new NotImplementedException();
    }
}