namespace LearnMicrosoft.Models;

public class Loan
{
    public Guid Id { get; set; }
    public Guid BookId { get; set; }
    public Guid ReaderId { get; set; }
    public DateOnly IssueDate { get; set; }
    public DateOnly DueDate { get; set; }
    public DateOnly? ReturnDate { get; set; } = null;
    public Loan(Guid bookId, Guid readerId, DateOnly issueDate, DateOnly dueDate)
    {
        Id = Guid.NewGuid();
        BookId = bookId;
        ReaderId = readerId;
        IssueDate = issueDate;
        DueDate = dueDate;
        ReturnDate = null;
    }
}