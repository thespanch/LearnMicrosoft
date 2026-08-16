using LearnMicrosoft.Models;

namespace LearnMicrosoft.Repositories;

public class InMemoryBookRepository : IRepository<Book>
{
    public IEnumerable<Book> GetAll()
    {
        throw new NotImplementedException();
    }

    public Book GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public void Add(Book entity)
    {
        throw new NotImplementedException();
    }

    public void Update(Book entity)
    {
        throw new NotImplementedException();
    }

    public void Delete(Guid id)
    {
        throw new NotImplementedException();
    }
}