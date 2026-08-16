using LearnMicrosoft.Enums;
using LearnMicrosoft.Models;

namespace LearnMicrosoft.Services;

public class LibraryService
{
    public void AddBook(string title, DateOnly publishDate, int copies, Guid authorId, Guid genreId)
    {
        throw new NotImplementedException();
    }

    public void AddReader(string firstName, string lastName, Gender gender)
    {
        throw new NotImplementedException();
    }
    public void BorrowBook(Guid bookId, Guid readerId)
    {
        throw new NotImplementedException();
    }

    public void ReturnBook(Guid loanId)
    {
        throw new NotImplementedException();
    }
    
    public void GetBookByAuthor(Guid authorId)
    {
        throw new NotImplementedException();
    }

    public void GetBookByGenre(Guid genreId)
    {
        
    }
    public void SearchBooks(string query)
    {
        throw new NotImplementedException();
    }

    /*public Loan GetOverdueLoans()
    {
        
    }*/

    public void GetReaderHistory(Guid readerId)
    {
        
    }

    public void GetMostPopularBooks(int top)
    {
        throw new NotImplementedException();
    }
}