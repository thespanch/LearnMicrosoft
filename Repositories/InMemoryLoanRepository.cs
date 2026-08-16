using LearnMicrosoft.Models;

namespace LearnMicrosoft.Repositories;

public class InMemoryLoanRepository:IRepository<Loan>
{
    public IEnumerable<Loan> GetAll()
    {
        throw new NotImplementedException();
    }

    public Loan GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public void Add(Loan entity)
    {
        throw new NotImplementedException();
    }

    public void Update(Loan entity)
    {
        throw new NotImplementedException();
    }

    public void Delete(Guid id)
    {
        throw new NotImplementedException();
    }
}